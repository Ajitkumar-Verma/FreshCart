using MappingConfiguration = AutoMapper.IConfigurationProvider;
using FreshCart.Common.Configuration;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Localization;
using FreshCart.Repository;
using FreshCart.Service;
using FreshCart.Api.Constants;
using FreshCart.Api.Middleware;
using FreshCart.Api.Swagger;
using FreshCart.Api.Validation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Reflection;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.DataProtection;
using FreshCart.IService.Auth;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.SetDefaultCulture(ApplicationLanguages.English).AddSupportedCultures(ApplicationLanguages.English, ApplicationLanguages.French).AddSupportedUICultures(ApplicationLanguages.English, ApplicationLanguages.French);
});
if (builder.Environment.IsDevelopment())
{
    var localConfiguration = new ConfigurationBuilder().SetBasePath(builder.Environment.ContentRootPath).AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false).Build();
    foreach (var setting in localConfiguration.AsEnumerable())
    {
        if (setting.Value is not null && string.IsNullOrWhiteSpace(builder.Configuration[setting.Key]))
        {
            builder.Configuration[setting.Key] = setting.Value;
        }
    }
}

if (builder.Environment.IsDevelopment())
{
    var diagnosticDirectory = builder.Configuration[DevelopmentDiagnosticsPolicy.DirectoryKey];
    if (string.IsNullOrWhiteSpace(diagnosticDirectory))
        diagnosticDirectory = DevelopmentDiagnosticsPolicy.DefaultDirectory;
    builder.Logging.AddProvider(new FreshCart.Api.Logging.DevelopmentErrorLoggerProvider(Path.GetFullPath(diagnosticDirectory, builder.Environment.ContentRootPath)));
}

var jwtSettings = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? throw new InvalidOperationException(ConfigurationErrorMessages.JwtSettingsMissing);
if (string.IsNullOrWhiteSpace(jwtSettings.Issuer) || string.IsNullOrWhiteSpace(jwtSettings.Audience) || jwtSettings.ExpirationMinutes is < 1 or > 1440 || jwtSettings.RefreshTokenExpirationDays is < FreshCart.Common.Auth.RefreshTokenOptions.MinimumLifetimeDays or > FreshCart.Common.Auth.RefreshTokenOptions.MaximumLifetimeDays)
    throw new InvalidOperationException(ConfigurationErrorMessages.JwtSettingsInvalid);
if (Encoding.UTF8.GetByteCount(jwtSettings.SigningKey) < AuthPolicy.MinimumJwtSigningKeyBytes)
    throw new InvalidOperationException(ConfigurationErrorMessages.JwtSigningKeyMissing);
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services.Configure<BootstrapOptions>(builder.Configuration.GetSection(BootstrapOptions.SectionName));
builder.Services.Configure<FreshCart.Common.Configuration.RazorpayOptions>(builder.Configuration.GetSection(FreshCart.Common.Configuration.RazorpayOptions.SectionName));
builder.Services.Configure<FreshCart.Common.Configuration.SmtpOptions>(builder.Configuration.GetSection(FreshCart.Common.Configuration.SmtpOptions.SectionName));
builder.Services.Configure<FreshCart.Common.Configuration.ImageStorageOptions>(builder.Configuration.GetSection(FreshCart.Common.Configuration.ImageStorageOptions.SectionName));
builder.Services.AddOptions<OrderNotificationOptions>().Bind(builder.Configuration.GetSection(OrderNotificationOptions.SectionName)).Validate(options => options.Language is "en" or "fr", "OrderNotifications:Language must be en or fr.").Validate(options => string.IsNullOrWhiteSpace(options.FrontendUrl) || Uri.TryCreate(options.FrontendUrl, UriKind.Absolute, out var url) && url.Scheme is "http" or "https" && options.FrontendUrl.Length <= 300, "OrderNotifications:FrontendUrl must be an absolute HTTP(S) URL of at most 300 characters.").ValidateOnStart();
builder.Services.AddFreshCartServices();
var protectionSettings = builder.Configuration.GetSection(DataProtectionKeyOptions.SectionName).Get<DataProtectionKeyOptions>() ?? new DataProtectionKeyOptions();
var dataProtection = builder.Services.AddDataProtection().SetApplicationName(PasswordPolicy.ProtectionApplicationName);
if (!string.IsNullOrWhiteSpace(protectionSettings.KeyDirectory))
    dataProtection.PersistKeysToFileSystem(new DirectoryInfo(Path.GetFullPath(protectionSettings.KeyDirectory, builder.Environment.ContentRootPath)));
builder.Services.Configure<DataProtectionKeyOptions>(builder.Configuration.GetSection(DataProtectionKeyOptions.SectionName));
builder.Services.AddOptions<PasswordRecoveryOptions>().Bind(builder.Configuration.GetSection(PasswordRecoveryOptions.SectionName)).Validate(options => options.Language is "en" or "fr", "PasswordRecovery:Language must be en or fr.").Validate(options => string.IsNullOrWhiteSpace(options.ResetUrl) || Uri.TryCreate(options.ResetUrl, UriKind.Absolute, out var url) && url.Scheme is "http" or "https" && string.IsNullOrEmpty(url.Fragment) && string.IsNullOrEmpty(url.Query) && string.IsNullOrEmpty(url.UserInfo) && options.ResetUrl.Length <= 1000, "PasswordRecovery:ResetUrl must be an absolute HTTP(S) URL without query, fragment, or credentials.").ValidateOnStart();
builder.Services.AddOptions<EmailVerificationOptions>().Bind(builder.Configuration.GetSection(EmailVerificationOptions.SectionName)).Validate(options => options.Language is "en" or "fr", "EmailVerification:Language must be en or fr.").Validate(options => string.IsNullOrWhiteSpace(options.VerifyUrl) || Uri.TryCreate(options.VerifyUrl, UriKind.Absolute, out var url) && url.Scheme is "http" or "https" && string.IsNullOrEmpty(url.Query) && string.IsNullOrEmpty(url.Fragment) && string.IsNullOrEmpty(url.UserInfo) && options.VerifyUrl.Length <= 1000, "EmailVerification:VerifyUrl must be an absolute HTTP(S) URL without query, fragment or credentials.").ValidateOnStart();
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy(PasswordPolicy.RateLimitPolicy, context => RateLimitPartition.GetFixedWindowLimiter($"{context.Connection.RemoteIpAddress}:{context.GetEndpoint()?.DisplayName}", _ => new FixedWindowRateLimiterOptions { PermitLimit = PasswordPolicy.RequestsPerWindow, Window = TimeSpan.FromMinutes(PasswordPolicy.WindowMinutes), QueueLimit = 0 }));
    options.OnRejected = async (context, cancellationToken) => await WriteAuthorizationErrorAsync(context.HttpContext, StatusCodes.Status429TooManyRequests, PasswordPolicy.TooManyRequests);
});
var connectionString = builder.Configuration.GetConnectionString(DatabaseOptions.ConnectionName);
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(ConfigurationErrorMessages.DatabaseConnectionMissing);
builder.Services.AddFreshCartRepositories(connectionString);
builder.Services.AddSingleton<IErrorLocalizer, ErrorLocalizer>();
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
    options.AddPolicy("FreshCartFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
    });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.DescribeAllParametersInCamelCase();
    var xmlFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileName));
    options.AddSecurityDefinition(SwaggerConstants.BearerSecurityScheme, new Microsoft.OpenApi.Models.OpenApiSecurityScheme { Name = SwaggerConstants.AuthorizationHeader, In = Microsoft.OpenApi.Models.ParameterLocation.Header, Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http, Scheme = SwaggerConstants.HttpAuthorizationScheme, BearerFormat = SwaggerConstants.JwtTokenFormat, Description = "Enter a JWT access token. Swagger adds the Bearer prefix to requests." });
    options.OperationFilter<AuthorizeOperationFilter>();
});
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var localizer = context.HttpContext.RequestServices.GetRequiredService<IErrorLocalizer>();
        var language = context.HttpContext.Request.Headers[HttpHeaderNames.AcceptLanguage].FirstOrDefault();
        const int statusCode = StatusCodes.Status400BadRequest;
        var validationMessage = context.ModelState.Values
            .SelectMany(value => value.Errors)
            .Where(error => error.Exception is null)
            .Select(error => error.ErrorMessage)
            .FirstOrDefault(message => !string.IsNullOrWhiteSpace(message));

        var fallback = localizer.GetMessage(AppErrorCodes.Validation, language);
        var fieldErrors = ModelStateErrors.Create(context.ModelState, fallback);
        var response = new ValidationApiResponse(
            statusCode,
            AppErrorCodes.Validation,
            validationMessage ?? fallback,
            context.HttpContext.TraceIdentifier,
            context.HttpContext.Request.Path,
            fieldErrors);

        return new ObjectResult(response)
        {
            StatusCode = statusCode
        };
    };
});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SigningKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(30),
        RoleClaimType = TokenClaimNames.Role,
        NameClaimType = TokenClaimNames.Name
    };
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var passwords = context.HttpContext.RequestServices.GetRequiredService<IPasswordService>();
            var accounts = context.HttpContext.RequestServices.GetRequiredService<IAccountSecurityService>();
            if (!Guid.TryParse(context.Principal?.FindFirstValue(TokenClaimNames.Subject), out var userId) || !Guid.TryParse(context.Principal?.FindFirstValue(TokenClaimNames.SessionId), out var sessionId) || !await accounts.IsSessionActiveAsync(userId, sessionId) || !await passwords.IsSessionValidAsync(userId, context.Principal?.FindFirstValue(TokenClaimNames.SecurityStamp)))
                context.Fail("The account session is no longer valid.");
        },
        OnChallenge = async context =>
        {
            context.HandleResponse();
            await WriteAuthorizationErrorAsync(context.HttpContext, StatusCodes.Status401Unauthorized, AppErrorCodes.Unauthorized);
        },
        OnForbidden = async context =>
        {
            await WriteAuthorizationErrorAsync(context.HttpContext, StatusCodes.Status403Forbidden, AppErrorCodes.Forbidden);
        }
    };
});
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});
var app = builder.Build();
app.Services.GetRequiredService<MappingConfiguration>().AssertConfigurationIsValid();
_ = app.Services.GetRequiredService<IErrorLocalizer>();
app.UseRequestLocalization();
app.UseMiddleware<ApiExceptionMiddleware>();
app.UseCors("FreshCartFrontend");
var imageStorageOptions = app.Configuration.GetSection(FreshCart.Common.Configuration.ImageStorageOptions.SectionName).Get<FreshCart.Common.Configuration.ImageStorageOptions>() ?? new();
var imageStorageRoot = Path.GetFullPath(Path.IsPathRooted(imageStorageOptions.Directory) ? imageStorageOptions.Directory : Path.Combine(app.Environment.ContentRootPath, imageStorageOptions.Directory));
Directory.CreateDirectory(imageStorageRoot);
app.UseStaticFiles(new StaticFileOptions { FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(imageStorageRoot), RequestPath = "/uploads" });
if (app.Environment.IsDevelopment())
{
    // Serves wwwroot/swagger/endpoint-filter.js, which lets the filter box search paths and summaries.
    app.UseStaticFiles();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DocumentTitle = "FreshCart API";
        // The filter box searches endpoints by tag, path, method or summary; requests show how long they took.
        options.EnableFilter();
        options.InjectJavascript("endpoint-filter.js");
        options.DisplayRequestDuration();
        options.DocExpansion(DocExpansion.None);
    });
}

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.UseMiddleware<ApiAuditLogMiddleware>();
app.MapControllers();
app.Run();
static async Task WriteAuthorizationErrorAsync(HttpContext context, int statusCode, string errorCode)
{
    if (context.Response.HasStarted)
        return;
    var localizer = context.RequestServices.GetRequiredService<IErrorLocalizer>();
    var language = context.Request.Headers[HttpHeaderNames.AcceptLanguage].FirstOrDefault();
    context.Response.StatusCode = statusCode;
    await context.Response.WriteAsJsonAsync(new FreshCart.Common.Contracts.ApiResponse<object?>(statusCode, false, errorCode, localizer.GetMessage(errorCode, language), null, context.TraceIdentifier, context.Request.Path));
}
