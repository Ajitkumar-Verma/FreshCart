param(
    [string] $ApiAssembly = '',
    [string] $Server = '(localdb)\MSSQLLocalDB',
    [int] $ApiPort = 5097,
    [int] $SmtpPort = 2527,
    [string] $SqlPackage = 'C:/Program Files/Microsoft Visual Studio/2022/Community/Common7/IDE/Extensions/Microsoft/SQLDB/DAC/SqlPackage.exe'
)
$ErrorActionPreference = 'Stop'
$freshCartRoot = Split-Path $PSScriptRoot
$freshCartSource = Join-Path $freshCartRoot 'FreshCart-API'
$freshCartDatabase = 'FreshCartOrderTest_' + [guid]::NewGuid().ToString('N')
$freshCartOutput = Join-Path $freshCartSource 'API/FreshCart.Api/obj/OrderApiSmoke'
New-Item -ItemType Directory -Path $freshCartOutput -Force | Out-Null
$freshCartApiUrl = "http://127.0.0.1:$ApiPort"
$freshCartProcess = $null
$freshCartSmtpJob = $null
$freshCartPassword = [guid]::NewGuid().ToString('N') + 'Aa1!'
$freshCartEnvironment = @{}
function Assert-OrderTest($Condition, [string] $Message) {
    if (-not $Condition) { throw $Message }
}
function Invoke-OrderApi([string] $Method, [string] $Path, $Body = $null, [string] $Token = '', [int] $Expected = 200, $ExtraHeaders = @{}) {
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
    Assert-OrderTest ($LASTEXITCODE -eq 0) 'SQL publish failed. See publish.log.'
    $freshCartSettings = @{
        ASPNETCORE_ENVIRONMENT='Development'
        ASPNETCORE_URLS=$freshCartApiUrl
        Jwt__SigningKey=[Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(64))
        Bootstrap__SuperUserKey=[guid]::NewGuid().ToString('N')
        ConnectionStrings__FreshCart="Server=$Server;Database=$freshCartDatabase;Integrated Security=True;TrustServerCertificate=True"
        ImageStorage__Directory=(Join-Path $freshCartOutput 'uploads')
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
    $freshCartSmtpJob = Start-Process $freshCartSmtpExecutable -ArgumentList '-NoProfile', '-File', ('"' + $freshCartSmtpScript + '"'), '-Port', "$SmtpPort" -WindowStyle Hidden -PassThru
    if (-not $ApiAssembly) { $ApiAssembly = Join-Path $freshCartSource 'API/FreshCart.Api/bin/Debug/net8.0/FreshCart.Api.dll' }
    $freshCartProcess = Start-Process dotnet -ArgumentList ('"' + $ApiAssembly + '"') -WorkingDirectory (Join-Path $freshCartSource 'API/FreshCart.Api') -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $freshCartOutput 'api.log') -RedirectStandardError (Join-Path $freshCartOutput 'api-error.log')
    $ready = $false
    for ($attempt = 0; $attempt -lt 30; $attempt++) {
        if ($freshCartProcess.HasExited) { throw 'Test API exited. See api-error.log.' }
        try { $null = Invoke-WebRequest "$freshCartApiUrl/swagger/v1/swagger.json"; $ready = $true; break } catch { Start-Sleep -Milliseconds 500 }
    }
    Assert-OrderTest $ready 'Test API did not start.'
    Write-Host 'Testing account setup and checkout.'
    $admin = Invoke-OrderApi POST 'superusers/bootstrap' @{email='admin@example.test'; password=$freshCartPassword; displayName='Test Administrator'} '' 200 @{'X-Bootstrap-Key'=$freshCartSettings.Bootstrap__SuperUserKey}
    $customer = Invoke-OrderApi POST 'auth/register' @{email='buyer@example.test'; password=$freshCartPassword; displayName='Test Purchaser'; phoneNumber='9999999999'}
    $other = Invoke-OrderApi POST 'auth/register' @{email='other@example.test'; password=$freshCartPassword; displayName='Other Purchaser'; phoneNumber='9999999999'}
    $null = Invoke-OrderApi POST 'users' @{email='owner@example.test'; password=$freshCartPassword; displayName='Shop Owner'; roleName='ShopOwner'} $admin.accessToken 201
    $owner = Invoke-OrderApi POST 'auth/login' @{email='owner@example.test'; password=$freshCartPassword}
    $category = Invoke-OrderApi POST 'categories' @{name='Fruit'; slug='fruit'} $admin.accessToken 201
    $selections = @()
    $products = @()
    for ($index = 0; $index -lt 2; $index++) {
        $shopToken = if ($index -eq 0) { $owner.accessToken } else { $admin.accessToken }
        $shop = Invoke-OrderApi POST 'shops' @{name="Test Shop $index"; slug="test-shop-$index"} $shopToken 201
        $null = Invoke-OrderApi PUT "shops/$($shop.id)/status" @{status=1} $admin.accessToken
        $branch = Invoke-OrderApi POST "shops/$($shop.id)/branches" @{name='Main'; addressLine='Warehouse road'; city='Pune'; postalCode='411001'} $shopToken 201
        $product = Invoke-OrderApi POST 'products' @{shopId=$shop.id; categoryId=$category.id; name="Apples $index"; sku="SKU-$index"; unitName='pack'; unitQuantity=1; unitPrice=100; currencyCode='INR'} $shopToken 201
        $products += $product
        $stock = Invoke-OrderApi POST "shops/$($shop.id)/inventory/branches/$($branch.id)/variants/$($product.productVariantId)" $null $shopToken 201
        $null = Invoke-OrderApi POST "shops/$($shop.id)/inventory/$($stock.id)/adjustments" @{quantity=100; reason='Test stock'} $shopToken
        $null = Invoke-OrderApi POST "shops/$($shop.id)/branches/$($branch.id)/delivery-zones" @{name='City'; postalCode='411001'; deliveryFee=25; minimumOrder=0} $shopToken 201
        $slot = Invoke-OrderApi POST "shops/$($shop.id)/branches/$($branch.id)/delivery-slots" @{startsAt='10:00:00'; endsAt='12:00:00'; capacity=50} $shopToken 201
        $selections += @{shopId=$shop.id; branchId=$branch.id; deliverySlotId=$slot.id; deliveryDate=[DateTime]::UtcNow.AddDays(1).ToString('yyyy-MM-dd')}
        $null = Invoke-OrderApi POST "cart/items/$($product.productVariantId)" @{quantity=2} $customer.accessToken
    }
    $addressBody = @{label='Home'; recipientName='Delivery Recipient'; phone='9999999999'; addressLine='Original street'; city='Pune'; postalCode='411001'; isDefault=$true}
    $address = Invoke-OrderApi POST 'addresses' $addressBody $customer.accessToken 201
    $null = Invoke-OrderApi POST 'coupons' @{code='TEN'; discountType=0; discountValue=10; minimumOrder=0; usageLimit=1; startsAt=[DateTime]::UtcNow.AddDays(-1).ToString('o'); endsAt=[DateTime]::UtcNow.AddDays(2).ToString('o')} $admin.accessToken 201
    $null = Invoke-OrderApi GET 'coupons/available' $null '' 401
    $null = Invoke-OrderApi GET 'coupons' $null $customer.accessToken 403
    foreach ($offer in @(
        @{code='FIXED'; discountType=1; discountValue=25; minimumOrder=0},
        @{code='SHOP'; discountType=0; discountValue=10; minimumOrder=0; shopId=$selections[0].shopId},
        @{code='TOO-HIGH'; discountType=1; discountValue=25; minimumOrder=500},
        @{code='OLD'; discountType=1; discountValue=25; minimumOrder=0; startsAt=[DateTime]::UtcNow.AddDays(-3).ToString('o'); endsAt=[DateTime]::UtcNow.AddDays(-2).ToString('o')},
        @{code='FUTURE'; discountType=1; discountValue=25; minimumOrder=0; startsAt=[DateTime]::UtcNow.AddDays(2).ToString('o'); endsAt=[DateTime]::UtcNow.AddDays(3).ToString('o')}
    )) {
        if (-not $offer.ContainsKey('startsAt')) { $offer.startsAt=[DateTime]::UtcNow.AddDays(-1).ToString('o'); $offer.endsAt=[DateTime]::UtcNow.AddDays(2).ToString('o') }
        $null = Invoke-OrderApi POST 'coupons' $offer $admin.accessToken 201
    }
    $offers = @(Invoke-OrderApi GET 'coupons/available' $null $customer.accessToken)
    Assert-OrderTest ($offers.Count -eq 3 -and $offers[0].code -eq 'TEN' -and $offers[0].estimatedDiscount -eq 40) 'Offers eligibility or savings order is wrong.'
    Assert-OrderTest (($offers | Where-Object code -eq 'SHOP').estimatedDiscount -eq 20) 'Shop offer included another shop subtotal.'
    Assert-OrderTest (@(Invoke-OrderApi GET 'coupons/available' $null $other.accessToken).Count -eq 0) 'Offers exposed another customer cart.'
    $checkout = @{addressId=$address.id; shops=$selections; paymentMethod=0; couponCode='TEN'}
    $quote = Invoke-OrderApi POST 'orders/checkout/preview' $checkout $customer.accessToken
    Assert-OrderTest ($quote.grandTotal -eq 410) 'Preview must include two shops, delivery and coupon.'
    Assert-OrderTest ((Invoke-TestSql 'SELECT COUNT(*) FROM dbo.Orders') -eq '0') 'Preview created an order.'
    $order = Invoke-OrderApi POST 'orders/checkout' $checkout $customer.accessToken 201
    Assert-OrderTest ($order.grandTotal -eq $quote.grandTotal) 'Checkout differs from preview.'
    $null = Invoke-OrderApi POST "cart/items/$($products[0].productVariantId)" @{quantity=2} $customer.accessToken
    $usedOffers = @(Invoke-OrderApi GET 'coupons/available' $null $customer.accessToken)
    Assert-OrderTest (-not ($usedOffers.code -contains 'TEN')) 'Exhausted coupon was offered again.'

    $invoice = Invoke-OrderApi GET "orders/$($order.id)/invoice" $null $customer.accessToken
    Assert-OrderTest ($invoice.historicalDetailsAvailable -and $invoice.shipments.Count -eq 2) 'Missing immutable document.'
    Assert-OrderTest (($invoice.shipments | Measure-Object grandTotal -Sum).Sum -eq 410) 'Shop discount allocation does not reconcile.'
    $addressBody.addressLine = 'Changed street'
    $null = Invoke-OrderApi PUT "addresses/$($address.id)" $addressBody $customer.accessToken
    $invoice = Invoke-OrderApi GET "orders/$($order.id)/invoice" $null $customer.accessToken
    Assert-OrderTest ($invoice.deliveryAddress.addressLine -eq 'Original street') 'Historical address changed.'
    $null = Invoke-OrderApi GET "orders/$($order.id)/invoice" $null $other.accessToken 404
    $null = Invoke-OrderApi GET "orders/$($order.id)/invoice" $null $owner.accessToken 404
    $scoped = Invoke-OrderApi GET "orders/$($order.id)" $null $owner.accessToken
    Assert-OrderTest ($scoped.isShopScoped -and $scoped.shopOrders.Count -eq 1 -and $null -eq $scoped.document) 'Shop access leaked another shop or customer document.'
    Invoke-WebRequest "$freshCartApiUrl/api/orders/$($order.id)/invoice/pdf" -Headers @{Authorization="Bearer $($customer.accessToken)"} -OutFile (Join-Path $freshCartOutput 'invoice.pdf')
    $pdfBytes = [IO.File]::ReadAllBytes((Join-Path $freshCartOutput 'invoice.pdf'))
    Assert-OrderTest ([Text.Encoding]::ASCII.GetString($pdfBytes,0,5) -eq '%PDF-') 'Download is not a PDF.'
    $shopOrder = $invoice.shipments[0]
    $null = Invoke-OrderApi PUT "shops/$($shopOrder.shopId)/orders/$($shopOrder.shopOrderId)/status" @{status=1} $admin.accessToken
    $before = Invoke-TestSql 'SELECT COUNT(*) FROM dbo.OrderEmails'
    $null = Invoke-OrderApi PUT "shops/$($shopOrder.shopId)/orders/$($shopOrder.shopOrderId)/status" @{status=1} $admin.accessToken
    Assert-OrderTest ((Invoke-TestSql 'SELECT COUNT(*) FROM dbo.OrderEmails') -eq $before) 'Repeated status generated another email.'
    $null = Invoke-OrderApi PUT "shops/$($shopOrder.shopId)/orders/$($shopOrder.shopOrderId)/status" @{status=5} $admin.accessToken 409
    Assert-OrderTest ((Invoke-TestSql 'SELECT COUNT(*) FROM dbo.OrderEmails') -eq $before) 'Invalid status generated an email.'
    $notifications = @(Invoke-OrderApi GET 'notifications' $null $customer.accessToken)
    Assert-OrderTest ($notifications.Count -ge 2) 'Order events did not create inbox entries.'
    $null = Invoke-TestSql "UPDATE dbo.Payments SET Status = 1, PaidAt = SYSUTCDATETIME() WHERE OrderId = '$($order.id)'; UPDATE dbo.Orders SET PaymentStatus = 1 WHERE Id = '$($order.id)';"
    $null = Invoke-OrderApi POST "orders/$($order.id)/cancel" $null $customer.accessToken
    $invoice = Invoke-OrderApi GET "orders/$($order.id)/invoice" $null $customer.accessToken
    Assert-OrderTest ($invoice.amountDue -eq 0 -and $invoice.timeline.Count -gt 2) 'Cancellation or timeline is incorrect.'
    Assert-OrderTest ($invoice.payment.status -eq 1 -and $invoice.amountPaid -eq 410) 'Cancellation lost the paid payment record.'
    $refund = Invoke-OrderApi POST "orders/$($order.id)/refunds" @{amount=10; reason='Test refund'} $customer.accessToken 201
    $null = Invoke-OrderApi PUT "refunds/$($refund.id)/settlement" @{status=1; gatewayReference='test-refund-receipt'} $admin.accessToken
    $refundedInvoice = Invoke-OrderApi GET "orders/$($order.id)/invoice" $null $customer.accessToken
    Assert-OrderTest ($refundedInvoice.amountRefunded -eq 10 -and $refundedInvoice.totals.grandTotal -eq 410) 'Refund changed billed amount or was omitted.'
    $null = Invoke-OrderApi GET 'order-emails' $null $customer.accessToken 403
    Write-Host 'Checking queued email delivery.'
    $deadline = [DateTime]::UtcNow.AddSeconds(90)
    do {
        $pending = Invoke-TestSql 'SELECT COUNT(*) FROM dbo.OrderEmails WHERE Status <> 2'
        if ($pending -eq '0') { break }
        Start-Sleep -Seconds 2
    } while ([DateTime]::UtcNow -lt $deadline)
    Assert-OrderTest ($pending -eq '0') 'Outbox emails were not delivered to local SMTP.'
    Assert-OrderTest ((Invoke-TestSql 'SELECT COUNT(*) FROM dbo.OrderEmails WHERE Attempts > 1') -ge 1) 'Temporary SMTP failure was not retried.'
    $longItem = @{Id=[guid]::NewGuid().ToString(); ProductName=('Seasonal apples from the orchard with a long descriptive product name. ' * 2); UnitName='pack'; Quantity=1; UnitPrice=0; LineTotal=0} | ConvertTo-Json -Compress
    $escapedItem = $longItem.Replace("'", "''")
    $null = Invoke-TestSql "DECLARE @i INT = 0; WHILE @i < 20 BEGIN UPDATE dbo.OrderDocuments SET SnapshotJson = JSON_MODIFY(SnapshotJson, 'append $.Shipments[0].Items', JSON_QUERY(N'$escapedItem')) WHERE OrderId = '$($order.id)'; SET @i += 1; END"
    Invoke-WebRequest "$freshCartApiUrl/api/orders/$($order.id)/invoice/pdf" -Headers @{Authorization="Bearer $($customer.accessToken)"} -OutFile (Join-Path $freshCartOutput 'invoice-multipage.pdf')

    $null = Invoke-TestSql "UPDATE dbo.OrderDocuments SET IsDeleted = 1 WHERE OrderId = '$($order.id)'"
    $legacy = Invoke-OrderApi GET "orders/$($order.id)/invoice" $null $customer.accessToken
    Assert-OrderTest (-not $legacy.historicalDetailsAvailable -and $null -eq $legacy.deliveryAddress) 'Legacy data was presented as historical.'
    'PASS: preview, checkout, discount allocation, snapshots, PDF, access isolation, status events, cancellation, SMTP and legacy fallback.'
} finally {
    if ($freshCartProcess -and -not $freshCartProcess.HasExited) { Stop-Process -Id $freshCartProcess.Id }
    if ($freshCartSmtpJob -and -not $freshCartSmtpJob.HasExited) { Stop-Process -Id $freshCartSmtpJob.Id }
    foreach ($name in $freshCartEnvironment.Keys) { [Environment]::SetEnvironmentVariable($name,$freshCartEnvironment[$name]) }
    if ($freshCartDatabase -match '^FreshCartOrderTest_[0-9a-f]{32}$') {
        & sqlcmd -S $Server -d master -E -C -b -Q "IF DB_ID(N'$freshCartDatabase') IS NOT NULL BEGIN ALTER DATABASE [$freshCartDatabase] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$freshCartDatabase]; END"
        if ($LASTEXITCODE -ne 0) { Write-Warning "Temporary database cleanup failed for $freshCartDatabase." }
    }
}

