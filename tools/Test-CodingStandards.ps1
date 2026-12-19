param([string] $CommonAssembly = '')
$ErrorActionPreference = 'Stop'
$source = Join-Path (Split-Path $PSScriptRoot) 'FreshCart-API'
$failures = [Collections.Generic.List[string]]::new()
function Assert-Standard($Condition, [string] $Message) {
    if (-not $Condition) { $failures.Add($Message) }
}
$roots = @('Model','API','BusinessLayer','DataLayer')
$files = foreach ($root in $roots) {
    Get-ChildItem -LiteralPath (Join-Path $source $root) -Recurse -Filter '*.cs' -File |
        Where-Object { $_.FullName -notmatch '[\\/](obj|bin)[\\/]' }
}
# The stopping token of a BackgroundService, the readiness timeout and the Razorpay HTTP timeouts are the only cancellation left.
$cancellationAllowed = @('OrderEmailWorker.cs','PaymentReconciliationWorker.cs','LoyaltyWorker.cs','ProductAlertWorker.cs','ReadinessController.cs','RazorpayGateway.cs')
foreach ($file in $files) {
    $text = [IO.File]::ReadAllText($file.FullName)
    Assert-Standard ($text -notmatch '(?m)^\s*(?:(?:public|private|internal|protected|sealed|readonly|partial)\s+)*record\s+(?:class\s+|struct\s+)?\w+') "$($file.FullName): use classes instead of records."
    Assert-Standard ($text -notmatch '\{\s*get;\s*init;\s*\}') "$($file.FullName): use get/set properties instead of init."
    if ($file.FullName -match '[\\/]FreshCart.Common[\\/]' -and $file.FullName -notmatch '[\\/](Exceptions|Persistence)[\\/]') {
        Assert-Standard ($text -notmatch '\{\s*get;\s*\}') "$($file.FullName): DTO properties must have public setters."
    }
    if ($file.FullName -match '[\\/]FreshCart\.(IService|IRepository)[\\/]') {
        Assert-Standard ($text -notmatch '(?m)^\s*public\s+(?:sealed\s+)?class\s+') "$($file.FullName): shared DTO classes belong in Common, outside interface files."
        $lines = $text -split '\r?\n'
        for ($index = 0; $index -lt $lines.Length; $index++) {
            if ($lines[$index] -match '^\s*(?:Task(?:<.+>)?|bool|string|Guid|AuthResponse)\s+\w+(?:<.+>)?\(') {
                $documentation = [Collections.Generic.List[string]]::new()
                for ($back = $index - 1; $back -ge 0 -and $lines[$back] -match '^\s*///'; $back--) { $documentation.Add($lines[$back]) }
                Assert-Standard ($documentation -match '<summary>.*</summary>') "$($file.FullName):$($index+1): interface methods require a one-line XML summary."
            }
        }
    }
    Assert-Standard ($text -cnotmatch '\bBaseService\b') "$($file.FullName): BaseService was replaced by ServiceBase and ICoreServices."
    Assert-Standard ($text -cnotmatch 'CommandType\.Text') "$($file.FullName): data access calls stored procedures only (no CommandType.Text)."
    if ($file.Name -notin $cancellationAllowed) {
        Assert-Standard ($text -cnotmatch '\bCancellationToken\b') "$($file.FullName): no CancellationToken outside the host stopping token, the readiness timeout and the Razorpay HTTP timeouts."
    }
    if ($file.FullName -match '[\\/]Controllers[\\/]') {
        Assert-Standard ($text -notmatch '(?m)^using FreshCart\.(IRepository|Repository|Service)\b') "$($file.FullName): controllers must depend on service interfaces."
        Assert-Standard ($text -notmatch 'FreshCart\.Common\.Entities') "$($file.FullName): controllers map requests, DTOs and responses; they never reference entities."
    }
    if ($file.FullName -match '[\\/]FreshCart.Service[\\/]') {
        Assert-Standard ($text -notmatch '(?m)^using (?:Dapper|FreshCart.Repository)\b') "$($file.FullName): services must depend on repository interfaces."
        foreach ($declaration in [regex]::Matches($text, '(?s)\bclass\s+(\w+)\s*\((.*?)\)\s*:\s*([^\r\n{]+)')) {
            if ($declaration.Groups[2].Value -match '\bI\w+Repository\b') {
                Assert-Standard ($declaration.Groups[3].Value -match '\bServiceBase\b') "$($file.FullName): $($declaration.Groups[1].Value) uses repositories, so it must derive from ServiceBase."
            }
        }
    }
    if ($file.FullName -match '[\\/]FreshCart.Repository[\\/]') {
        Assert-Standard ($text -notmatch 'parameters: new \{') "$($file.FullName): format Dapper parameter objects on separate lines."
        Assert-Standard ($text -notmatch '\b(?:GetConnectionAsync|BeginAsync|CommandDefinition)\b') "$($file.FullName): repositories use unitOfWork.Connection and unitOfWork.Transaction, never GetConnectionAsync, BeginAsync or CommandDefinition."
        if ($file.Name -like '*Repository.cs') {
            foreach ($method in [regex]::Matches($text, '(?m)^\s*public\s+(?:async\s+)?(?:static\s+)?[\w<>\[\],\.\? ]+?\s+(\w+)\s*\(\s*(?!IUnitOfWork unitOfWork\b)')) {
                Assert-Standard $false "$($file.FullName): repository method $($method.Groups[1].Value) must take IUnitOfWork unitOfWork as its first parameter."
            }
        }
    }
}

$databaseRoot = Join-Path $source 'Database/FreshCart.Database'
[xml] $project = Get-Content -LiteralPath (Join-Path $databaseRoot 'FreshCart.Database.sqlproj') -Raw
$includes = @($project.SelectNodes('//*[local-name()="Build"]/@Include') | ForEach-Object { $_.Value.Replace('\','/') })
foreach ($group in ($includes | Group-Object)) {
    Assert-Standard ($group.Count -eq 1) "SQL project includes $($group.Name) more than once."
}
foreach ($folder in @('Tables','Stored Procedures')) {
    foreach ($sql in (Get-ChildItem -LiteralPath (Join-Path $databaseRoot $folder) -Filter '*.sql' -File)) {
        Assert-Standard ($includes -contains "$folder/$($sql.Name)") "$($sql.FullName): missing from SQL project manifest."
        $definition = [IO.File]::ReadAllText($sql.FullName)
        $pattern = if ($folder -eq 'Tables') { '(?im)^CREATE TABLE\s+dbo\.(\w+)' } else { '(?im)^CREATE PROCEDURE\s+dbo\.(\w+)' }
        $objects = [regex]::Matches($definition,$pattern)
        Assert-Standard ($objects.Count -eq 1 -and $objects[0].Groups[1].Value -eq $sql.BaseName) "$($sql.FullName): use one matching SQL object per file."
        if ($folder -eq 'Stored Procedures') {
            Assert-Standard ($definition -notmatch '(?im)^\s*(?:BEGIN TRAN(?:SACTION)?|COMMIT(?: TRAN(?:SACTION)?)?|ROLLBACK(?: TRAN(?:SACTION)?)?|EXEC(?:UTE)?\s+dbo\.)\b') "$($sql.FullName): transaction workflows belong in services."
        }
    }
}

$english = Get-Content -LiteralPath (Join-Path $source 'Model/FreshCart.Common/Resources/Errors.en.json') -Raw | ConvertFrom-Json -AsHashtable
$french = Get-Content -LiteralPath (Join-Path $source 'Model/FreshCart.Common/Resources/Errors.fr.json') -Raw | ConvertFrom-Json -AsHashtable
Assert-Standard (@(Compare-Object @($english.Keys | Sort-Object) @($french.Keys | Sort-Object)).Count -eq 0) 'English and French catalogs must contain the same message keys.'

# These checks protect MVC validation and wire formats while changing DTO declaration styles.
$common = if ($CommonAssembly) { $CommonAssembly } else { Join-Path $source 'Model/FreshCart.Common/bin/Debug/net8.0/FreshCart.Common.dll' }
if (-not (Test-Path -LiteralPath $common)) { throw 'Build the API before running coding-standard checks.' }
Add-Type -Path $common
$expectedPaymentNames = @{
    ([FreshCart.Common.Constants.PaymentStatuses]::Pending) = 'Pending'
    ([FreshCart.Common.Constants.PaymentStatuses]::Paid) = 'Paid'
    ([FreshCart.Common.Constants.PaymentStatuses]::Cancelled) = 'Cancelled'
    ([FreshCart.Common.Constants.PaymentStatuses]::Failed) = 'Failed'
    ([FreshCart.Common.Constants.PaymentStatuses]::PartiallyRefunded) = 'Partially refunded'
    ([FreshCart.Common.Constants.PaymentStatuses]::Refunded) = 'Refunded'
}
foreach ($entry in $expectedPaymentNames.GetEnumerator()) {
    $key = [FreshCart.Common.Constants.OrderStatusNames]::PaymentResourceKey($entry.Key)
    Assert-Standard ($english[$key] -eq $entry.Value) "Payment status $($entry.Key) has an incorrect document label."
}
$request = [FreshCart.Common.Requests.Post.Auth.ResetPasswordRequest]::new()
$results = [Collections.Generic.List[ComponentModel.DataAnnotations.ValidationResult]]::new()
$context = [ComponentModel.DataAnnotations.ValidationContext]::new($request)
$valid = [ComponentModel.DataAnnotations.Validator]::TryValidateObject($request,$context,$results,$true)
Assert-Standard (-not $valid -and $results.Count -eq 3) 'Reset request lost required-property validation.'
$request.Email = 'buyer@example.test'
$request.Token = 'protected-token'
$request.NewPassword = 'short'
$results.Clear()
Assert-Standard (-not [ComponentModel.DataAnnotations.Validator]::TryValidateObject($request,$context,$results,$true)) 'Reset request lost password length validation.'
$request.NewPassword = 'ChangedPassword!123'
$results.Clear()
Assert-Standard ([ComponentModel.DataAnnotations.Validator]::TryValidateObject($request,$context,$results,$true)) 'Valid reset requests must pass property validation.'
$options = [System.Text.Json.JsonSerializerOptions]::new([System.Text.Json.JsonSerializerDefaults]::Web)
$json = [System.Text.Json.JsonSerializer]::Serialize($request,$request.GetType(),$options)
$roundTrip = [System.Text.Json.JsonSerializer]::Deserialize($json,$request.GetType(),$options)
Assert-Standard ($roundTrip.Email -eq $request.Email -and $roundTrip.Token -eq $request.Token -and $roundTrip.NewPassword -eq $request.NewPassword) 'Mutable request classes must preserve JSON round trips.'
$quote = [FreshCart.Common.Responses.Get.Orders.CheckoutQuoteResponse]::new()
$quote.Subtotal = 400
$quote.DeliveryFee = 50
$quote.DiscountAmount = 40
$quote.GrandTotal = 410
$quote.CurrencyCode = 'INR'
$quoteJson = [System.Text.Json.JsonSerializer]::Serialize($quote,$quote.GetType(),$options) | ConvertFrom-Json
Assert-Standard ($quoteJson.grandTotal -eq 410 -and $quoteJson.currencyCode -eq 'INR') 'Checkout quote JSON changed during the class conversion.'
if ($failures.Count -gt 0) { throw ($failures -join [Environment]::NewLine) }
"PASS: $($files.Count) C# source files checked; mutable DTOs, interface documentation, layer references, unit-of-work-first repositories, ServiceBase services, no cancellation tokens or entities in controllers, repository formatting, SQL manifests, localized messages, property validation and JSON compatibility."
