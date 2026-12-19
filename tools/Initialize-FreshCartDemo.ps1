<#
.SYNOPSIS
Creates the FreshCart demo accounts and loads the demo (dummy test) data into a database.

.DESCRIPTION
Demo accounts, all with the password given in -Password (it is never stored or written anywhere):
  demo.customer@freshcart.example   Customer      addresses, wishlists, orders, reviews belong to this account
  demo.shopowner@freshcart.example  ShopOwner     owns the three demo shops
  demo.staff@freshcart.example      ShopStaff     works in two of the shops
  demo.admin@freshcart.example      PlatformAdmin approves shops and sees every record

The accounts are registered through the API (POST api/auth/register), because only ASP.NET Identity may create the
password hash. Registration only creates Customer accounts, so the script then runs FreshCart-API\Database\FreshCart.Database\Seed\DemoData.sql,
which gives the owner and staff their roles and loads shops, branches, delivery zones and slots, products and stock,
coupons, loyalty programs, addresses, wishlists and orders in every status. The administrator role is granted with one
SQL insert, and only while the database has no platform administrator yet.

Run it again at any time: existing accounts are signed in instead of registered, and the demo SQL changes nothing
the second time. The database must already be published (tables, procedures, PostDeployment.sql reference data).
Demo data never belongs in PostDeployment.sql, so production publishes do not receive it.

Only the SQL part, when the accounts exist already:
  sqlcmd -S "(localdb)\MSSQLLocalDB" -d FreshCart -E -b -I -i FreshCart-API\Database\FreshCart.Database\Seed\DemoData.sql

.EXAMPLE
.\tools\Initialize-FreshCartDemo.ps1 -ApiBaseUrl https://localhost:5001 -Server '(localdb)\MSSQLLocalDB' -Database FreshCart -Password '<at least 12 characters>'
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$ApiBaseUrl,
    [Parameter(Mandatory)][string]$Server,
    [Parameter(Mandatory)][ValidatePattern('^[A-Za-z][A-Za-z0-9_]{0,127}$')][string]$Database,
    [Parameter(Mandatory)][ValidateLength(12, 128)][string]$Password
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Net.Http
$apiRoot = $ApiBaseUrl.TrimEnd('/') + '/api'
$demoSql = Join-Path $PSScriptRoot '..\FreshCart-API\Database\FreshCart.Database\Seed\DemoData.sql'

# Local development certificates are self-signed; trust them for localhost only.
$handler = New-Object System.Net.Http.HttpClientHandler
if (([Uri]$ApiBaseUrl).IsLoopback) { $handler.ServerCertificateCustomValidationCallback = [System.Net.Http.HttpClientHandler]::DangerousAcceptAnyServerCertificateValidator }
$client = New-Object System.Net.Http.HttpClient $handler
$client.Timeout = [TimeSpan]::FromSeconds(30)

$accounts = @(
    @{ email = 'demo.customer@freshcart.example'; displayName = 'Demo Customer'; phoneNumber = '9000000101' }
    @{ email = 'demo.shopowner@freshcart.example'; displayName = 'Demo Shop Owner'; phoneNumber = '9000000102' }
    @{ email = 'demo.staff@freshcart.example'; displayName = 'Demo Shop Staff'; phoneNumber = '9000000103' }
    @{ email = 'demo.admin@freshcart.example'; displayName = 'Demo Administrator'; phoneNumber = '9000000104' }
)
$adminEmail = 'demo.admin@freshcart.example'

<# Sends one JSON POST and returns the HTTP status code. #>
function Send-DemoPost {
    param([string]$Path, [hashtable]$Body)

    $json = ConvertTo-Json -InputObject $Body -Compress
    $content = New-Object System.Net.Http.StringContent $json, ([System.Text.Encoding]::UTF8), 'application/json'
    $response = $client.PostAsync("$apiRoot$Path", $content).GetAwaiter().GetResult()
    return [int]$response.StatusCode
}

<# Signs the account in; registers it first when the sign-in is refused. #>
function Register-DemoAccount($account) {
    $login = Send-DemoPost '/auth/login' @{ email = $account.email; password = $Password }
    if ($login -eq 200) { Write-Host "Demo account exists: $($account.email)"; return }
    if ($login -ne 401) { throw "Sign-in of $($account.email) failed with HTTP $login." }

    $registration = @{ email = $account.email; password = $Password; displayName = $account.displayName; phoneNumber = $account.phoneNumber }
    $created = Send-DemoPost '/auth/register' $registration
    if ($created -ne 200) { throw "Registration of $($account.email) failed with HTTP $created (an account may already use the email with another password)." }
    Write-Host "Demo account created: $($account.email)"
}

<# Runs a SQL batch against the demo database and stops on failure. #>
function Invoke-DemoSql {
    param([string]$Query, [string]$File)

    $arguments = @('-S', $Server, '-d', $Database, '-E', '-b', '-I', '-h', '-1', '-W')
    if ($File) { $arguments += @('-i', $File) } else { $arguments += @('-Q', $Query) }
    $output = & sqlcmd @arguments
    if ($LASTEXITCODE -ne 0) { throw "SQL failed: $output" }
    return $output
}

<# Makes the demo administrator a platform administrator when the database has none. #>
function Grant-DemoAdministrator {
    $query = @"
SET NOCOUNT ON;
DECLARE @Email NVARCHAR(256) = UPPER(N'$adminEmail');
DECLARE @RoleId UNIQUEIDENTIFIER = (SELECT [Id] FROM [dbo].[Roles] WHERE [NormalizedName] = N'PLATFORMADMIN' AND [IsDeleted] = 0);
DECLARE @UserId UNIQUEIDENTIFIER = (SELECT [Id] FROM [dbo].[Users] WHERE [NormalizedEmail] = @Email AND [IsDeleted] = 0);
IF @RoleId IS NOT NULL AND @UserId IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM [dbo].[UserRoles] WHERE [RoleId] = @RoleId AND [IsDeleted] = 0)
    INSERT [dbo].[UserRoles] ([UserId], [RoleId], [CreatedBy]) VALUES (@UserId, @RoleId, @UserId);
UPDATE [dbo].[Users] SET [EmailConfirmed] = 1 WHERE [Id] = @UserId AND [EmailConfirmed] = 0;
SELECT TOP (1) u.[Email] FROM [dbo].[UserRoles] ur INNER JOIN [dbo].[Users] u ON u.[Id] = ur.[UserId] WHERE ur.[RoleId] = @RoleId AND ur.[IsDeleted] = 0;
"@
    $admin = @(Invoke-DemoSql -Query $query | Where-Object { $_ -and $_.Trim() }) | Select-Object -First 1
    if ($admin -eq $adminEmail) { Write-Host "Platform administrator: $adminEmail" }
    else { Write-Warning "The database already has the platform administrator '$admin'; $adminEmail stays a Customer account." }
}

try {
    foreach ($account in $accounts) { Register-DemoAccount $account }
    Grant-DemoAdministrator
    Invoke-DemoSql -File (Resolve-Path -LiteralPath $demoSql) | Where-Object { $_ -and $_.Trim() } | ForEach-Object { Write-Host $_ }
    Write-Host 'FreshCart demo data is ready. Every demo account uses the password you passed in -Password.'
}
finally {
    Remove-Variable -Name Password -ErrorAction SilentlyContinue
    $client.Dispose()
}
