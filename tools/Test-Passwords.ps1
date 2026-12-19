param(
    [string] $ApiAssembly = '',
    [string] $Server = '(localdb)\MSSQLLocalDB',
    [int] $ApiPort = 5137,
    [int] $SmtpPort = 2567,
    [string] $SqlPackage = 'C:/Program Files/Microsoft Visual Studio/2022/Community/Common7/IDE/Extensions/Microsoft/SQLDB/DAC/SqlPackage.exe'
)
$ErrorActionPreference = 'Stop'
$freshCartRoot = Split-Path $PSScriptRoot
$freshCartSource = Join-Path $freshCartRoot 'FreshCart-API'
$freshCartDatabase = 'FreshCartPasswordTest_' + [guid]::NewGuid().ToString('N')
$freshCartOutput = Join-Path $freshCartSource 'API/FreshCart.Api/obj/PasswordApiSmoke'
New-Item -ItemType Directory -Path $freshCartOutput -Force | Out-Null
$freshCartApiUrl = "http://127.0.0.1:$ApiPort"
$freshCartProcess = $null
$freshCartSmtpJob = $null
$freshCartPassword = [guid]::NewGuid().ToString('N') + 'Aa1!'
$freshCartEnvironment = @{}
function Assert-PasswordTest($Condition, [string] $Message) {
    if (-not $Condition) { throw $Message }
}
function Invoke-PasswordApi([string] $Method, [string] $Path, $Body = $null, [string] $Token = '', [int] $Expected = 200, $ExtraHeaders = @{}) {
    $headers = @{} + $ExtraHeaders
    if ($Token) { $headers.Authorization = "Bearer $Token" }
    $parameters = @{Method=$Method; Uri="$freshCartApiUrl/api/$Path"; Headers=$headers; SkipHttpErrorCheck=$true; TimeoutSec=30}
    if ($null -ne $Body) {
        $parameters.ContentType = 'application/json'
        $parameters.Body = $Body | ConvertTo-Json -Depth 12 -Compress
    }
    $response = Invoke-WebRequest @parameters
    if ($response.StatusCode -ne $Expected) {
        throw "$Method $Path returned $($response.StatusCode), expected $Expected. $($response.Content)"
    }
    if ($Expected -ge 400) { return }
    return ($response.Content | ConvertFrom-Json).data
}
function Invoke-TestSql([string] $Query) {
    $queryPath = Join-Path $freshCartOutput 'query.sql'
    Set-Content -LiteralPath $queryPath -Value "SET NOCOUNT ON; $Query" -Encoding utf8BOM
    $result = & sqlcmd -S $Server -d $freshCartDatabase -E -C -b -h -1 -W -i $queryPath
    if ($LASTEXITCODE -ne 0) { throw 'Test database query failed.' }
    return ($result -join '').Trim()
}
try {
    & $SqlPackage /Action:Publish "/SourceFile:$freshCartSource/Database/FreshCart.Database/bin/Debug/FreshCart.Database.dacpac" "/TargetConnectionString:Server=$Server;Database=$freshCartDatabase;Integrated Security=True;TrustServerCertificate=True" /p:BlockOnPossibleDataLoss=True | Out-File (Join-Path $freshCartOutput 'publish.log')
    Assert-PasswordTest ($LASTEXITCODE -eq 0) 'SQL publish failed. See publish.log.'
    $freshCartSettings = @{
        ASPNETCORE_ENVIRONMENT='Development'
        ASPNETCORE_URLS=$freshCartApiUrl
        Jwt__SigningKey=[Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(64))
        Bootstrap__SuperUserKey=[guid]::NewGuid().ToString('N')
        ConnectionStrings__FreshCart="Server=$Server;Database=$freshCartDatabase;Integrated Security=True;TrustServerCertificate=True"
        ImageStorage__Directory=(Join-Path $freshCartOutput 'uploads')
        PasswordRecovery__ResetUrl='http://localhost/reset-password'
        Smtp__Host='127.0.0.1'
        Smtp__Port="$SmtpPort"
        Smtp__EnableSsl='false'
        Smtp__FromAddress='orders@example.test'
        Smtp__UserName=''
        Smtp__Password=''
    }
    foreach ($name in $freshCartSettings.Keys) {
        $freshCartEnvironment[$name] = [Environment]::GetEnvironmentVariable($name)
        [Environment]::SetEnvironmentVariable($name, $freshCartSettings[$name])
    }
    $freshCartSmtpExecutable = (Get-Process -Id $PID).Path
    $freshCartSmtpScript = Join-Path $PSScriptRoot 'Start-TestSmtp.ps1'
    $freshCartSmtpJob = Start-Process $freshCartSmtpExecutable -ArgumentList '-NoProfile', '-File', ('"' + $freshCartSmtpScript + '"'), '-Port', "$SmtpPort", '-AcceptAll', '-MessageDirectory', ('"' + $freshCartOutput + '"') -WindowStyle Hidden -PassThru
    if (-not $ApiAssembly) { $ApiAssembly = Join-Path $freshCartSource 'API/FreshCart.Api/bin/Debug/net8.0/FreshCart.Api.dll' }
    $freshCartProcess = Start-Process dotnet -ArgumentList ('"' + $ApiAssembly + '"') -WorkingDirectory (Join-Path $freshCartSource 'API/FreshCart.Api') -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $freshCartOutput 'api.log') -RedirectStandardError (Join-Path $freshCartOutput 'api-error.log')
    $ready = $false
    for ($attempt = 0; $attempt -lt 30; $attempt++) {
        if ($freshCartProcess.HasExited) { throw 'Test API exited. See api-error.log.' }
        try { $null = Invoke-WebRequest "$freshCartApiUrl/swagger/v1/swagger.json"; $ready = $true; break } catch { Start-Sleep -Milliseconds 500 }
    }
    Assert-PasswordTest $ready 'Test API did not start.'
    Write-Host 'Testing password recovery and credential changes.'
    $customer = Invoke-PasswordApi POST 'auth/register' @{email='password@example.test'; password=$freshCartPassword; displayName='Password Test'; phoneNumber='9999999999'}
    $unrelated = Invoke-PasswordApi POST 'auth/register' @{email='unrelated@example.test'; password=$freshCartPassword; displayName='Unrelated Test'; phoneNumber='9999999999'}
    $secondSession = Invoke-PasswordApi POST 'auth/login' @{email='password@example.test'; password=$freshCartPassword}
    function Read-ResetToken {
        $file = Get-ChildItem -LiteralPath $freshCartOutput -Filter '*.eml' | Sort-Object LastWriteTime -Descending | Select-Object -First 1
        Assert-PasswordTest ($null -ne $file) 'SMTP received no reset email.'
        $text = [IO.File]::ReadAllText($file.FullName).Replace("=`r`n",'').Replace("=`n",'')
        $text = [regex]::Replace($text, '=([0-9A-Fa-f]{2})', { param($match) [string][char][Convert]::ToInt32($match.Groups[1].Value,16) })
        $match = [regex]::Match($text, 'http://localhost/reset-password\?email=([^&\s]+)&token=([^\s]+)')
        Assert-PasswordTest $match.Success 'Reset email contains no usable link.'
        return [Uri]::UnescapeDataString($match.Groups[2].Value)
    }
    $unknown = Invoke-PasswordApi POST 'auth/forgot-password' @{email='missing@example.test'}
    $known = Invoke-PasswordApi POST 'auth/forgot-password' @{email='password@example.test'}
    Assert-PasswordTest ($unknown.message -eq $known.message -and $known.PSObject.Properties.Count -eq 1) 'Reset request disclosed account existence or token.'
    $oldReset = Read-ResetToken
    $null = Invoke-PasswordApi POST 'auth/change-password' @{currentPassword=$freshCartPassword; newPassword='ReplacementPassword!123'} '' 401
    $null = Invoke-PasswordApi POST 'auth/change-password' @{currentPassword='IncorrectPassword!123'; newPassword='ReplacementPassword!123'} $customer.accessToken 400
    $null = Invoke-PasswordApi POST 'auth/change-password' @{currentPassword=$freshCartPassword; newPassword=$freshCartPassword} $customer.accessToken 400
    $null = Invoke-PasswordApi POST 'auth/change-password' @{currentPassword=$freshCartPassword; newPassword='short'} $customer.accessToken 400
    $changedPassword = [guid]::NewGuid().ToString('N') + 'Ab2!'
    $null = Invoke-PasswordApi POST 'auth/change-password' @{currentPassword=$freshCartPassword; newPassword=$changedPassword} $customer.accessToken
    $null = Invoke-PasswordApi GET 'account/profile' $null $customer.accessToken 401
    $null = Invoke-PasswordApi GET 'account/profile' $null $secondSession.accessToken 401
    $null = Invoke-PasswordApi POST 'auth/refresh' @{refreshToken=$customer.refreshToken} '' 401
    $null = Invoke-PasswordApi POST 'auth/refresh' @{refreshToken=$secondSession.refreshToken} '' 401
    $null = Invoke-PasswordApi POST 'auth/login' @{email='password@example.test'; password=$freshCartPassword} '' 401
    $changedSession = Invoke-PasswordApi POST 'auth/login' @{email='password@example.test'; password=$changedPassword}
    $null = Invoke-PasswordApi GET 'account/profile' $null $unrelated.accessToken
    $null = Invoke-PasswordApi POST 'auth/reset-password' @{email='password@example.test'; token=$oldReset; newPassword='AnotherPassword!123'} '' 400
    $null = Invoke-PasswordApi POST 'auth/forgot-password' @{email='password@example.test'}
    $resetToken = Read-ResetToken
    $null = Invoke-PasswordApi POST 'auth/reset-password' @{email='unrelated@example.test'; token=$resetToken; newPassword='AnotherPassword!123'} '' 400
    $null = Invoke-PasswordApi POST 'auth/reset-password' @{email='password@example.test'; token='tampered-token'; newPassword='AnotherPassword!123'} '' 400
    $resetPassword = [guid]::NewGuid().ToString('N') + 'Cd3!'
    $resetRequest = @{email='password@example.test'; token=$resetToken; newPassword=$resetPassword}
    $null = Invoke-PasswordApi POST 'auth/reset-password' $resetRequest
    $null = Invoke-PasswordApi POST 'auth/reset-password' $resetRequest '' 400
    $null = Invoke-PasswordApi POST 'auth/reset-password' $resetRequest '' 429
    $null = Invoke-PasswordApi POST 'AUTH/RESET-PASSWORD/' $resetRequest '' 429
    $null = Invoke-PasswordApi GET 'account/profile' $null $changedSession.accessToken 401
    $null = Invoke-PasswordApi POST 'auth/refresh' @{refreshToken=$changedSession.refreshToken} '' 401
    $null = Invoke-PasswordApi POST 'auth/login' @{email='password@example.test'; password=$changedPassword} '' 401
    $newSession = Invoke-PasswordApi POST 'auth/login' @{email='password@example.test'; password=$resetPassword}
    $null = Invoke-PasswordApi GET 'account/profile' $null $newSession.accessToken
    $refreshed = Invoke-PasswordApi POST 'auth/refresh' @{refreshToken=$newSession.refreshToken}
    $null = Invoke-PasswordApi GET 'account/profile' $null $refreshed.accessToken
    Assert-PasswordTest ((Invoke-TestSql 'SELECT COUNT(*) FROM dbo.RefreshTokens WHERE RevokedAt IS NULL') -eq '2') 'Old refresh sessions survived password updates.'
    'PASS: generic recovery, SMTP link, current-password validation, weak/unchanged passwords, reset replay/tampering/account binding, session revocation, unrelated account isolation and rate limits.'
} finally {
    if ($freshCartProcess -and -not $freshCartProcess.HasExited) { Stop-Process -Id $freshCartProcess.Id }
    if ($freshCartSmtpJob -and -not $freshCartSmtpJob.HasExited) { Stop-Process -Id $freshCartSmtpJob.Id }
    foreach ($name in $freshCartEnvironment.Keys) { [Environment]::SetEnvironmentVariable($name,$freshCartEnvironment[$name]) }
    if ($freshCartDatabase -match '^FreshCartPasswordTest_[0-9a-f]{32}$') {
        & sqlcmd -S $Server -d master -E -C -b -Q "IF DB_ID(N'$freshCartDatabase') IS NOT NULL BEGIN ALTER DATABASE [$freshCartDatabase] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$freshCartDatabase]; END"
        if ($LASTEXITCODE -ne 0) { Write-Warning "Temporary database cleanup failed for $freshCartDatabase." }
    }
}

