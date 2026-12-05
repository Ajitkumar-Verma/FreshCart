# Email setup on Windows

SMTP sends verification links, password-reset links and order emails. The Identity index migration is a separate database task and does not configure email.

## Shared configuration and email workflows

appsettings.json contains the selected Gmail host, port, STARTTLS setting, sender and SMTP username. The password stays empty in that file; Smtp:Password is supplied by local User Secrets in Development or Smtp__Password/deployment secrets in production. No SMTP credential is stored in the database. appsettings.Development.json defines the localhost verification, reset and order links; configure trusted HTTPS destinations separately for deployment. Environment variables and User Secrets can override these defaults.

All email paths use IEmailSender/SmtpEmailSender. AccountEmailService sends a welcome message and requests the existing expiring verification link after successful self-registration, platform-administrator creation/bootstrap and managed-account creation. Reset/change password sends a security confirmation after commit; passwords and reset tokens are never included in that confirmation. Forgot password and manual verification keep their existing token and failure behavior. Order placement/status/payment/cancellation/refund/support messages continue through the persisted order email queue and its retry worker.

Account welcome, automatic verification and password-update confirmations are bounded immediate attempts after commit, not queued messages. A transport failure is logged by type without account credentials and does not undo the completed account/password operation. Customers can request another verification or reset link. Order email retries remain separate. Localhost email links must be opened on the computer running the frontend.

## Details to provide

Share the provider, SMTP host, port, security mode, sender email/name, SMTP username, trusted frontend URLs and test recipient. Do not share passwords or API keys in chat or source control.

Example for Gmail (replace the example address with your account):

| Setting | Example |
| --- | --- |
| Provider | Gmail |
| SMTP host | smtp.gmail.com |
| Port | 587 |
| Security | STARTTLS, Smtp:EnableSsl = true |
| Sender email | your-address@gmail.com |
| Sender name | FreshCart |
| SMTP username | your-address@gmail.com |
| Verification URL | http://localhost:5173/ |
| Password-reset URL | http://localhost:5173/reset-password |
| Test recipient | Your own email address |

Gmail uses an app password for this username/password SMTP integration, where the account permits app passwords; enable 2-Step Verification first. Use the app password locally, not your ordinary Google password. Organization policies can restrict app passwords. See [Google SMTP setup](https://knowledge.workspace.google.com/admin/gmail/send-email-from-a-printer-scanner-or-app?hl=en) and [Google app passwords](https://support.google.com/accounts/answer/185833).

The current sender uses .NET SmtpClient: EnableSsl=true means STARTTLS. Port 587 is appropriate for this example. Implicit TLS on port 465 requires a different client configuration/implementation; do not select it merely by changing the port.

## Enter credentials privately in Visual Studio

1. Right-click the **FreshCart.Api** project and select **Manage User Secrets**.
2. Merge the following keys into the existing JSON object. Keep any existing connection string and other settings. Replace the example addresses and the password placeholder locally.
3. Save and restart the API in **Development**. User Secrets belong to this Windows user and are outside the repository; they are development storage, not an encrypted production secret vault.

```json
{
  "Smtp:Host": "smtp.gmail.com",
  "Smtp:Port": 587,
  "Smtp:EnableSsl": true,
  "Smtp:FromAddress": "your-address@gmail.com",
  "Smtp:FromName": "FreshCart",
  "Smtp:UserName": "your-address@gmail.com",
  "Smtp:Password": "ENTER-YOUR-APP-PASSWORD-LOCALLY",
  "EmailVerification:VerifyUrl": "http://localhost:5173/",
  "PasswordRecovery:ResetUrl": "http://localhost:5173/reset-password"
}
```

For a deployed store, use the actual trusted HTTPS frontend domain and the deployment platform's secret store. Both URL values must be absolute HTTP(S) addresses without query, fragment or embedded credentials. The app adds its own account/token query parameters. Localhost links work only on the computer running the frontend; use that computer's browser for local verification/reset tests.

## Delivery check

After configuring the values, provide only the non-secret details above and confirm that the password has been saved locally. Specify the intended test recipient. Sending to that recipient must be authorized; no actual delivery is assumed from a settings check.

For an end-to-end check, sign in with an unverified account whose mailbox you control, open Your profile > Email verification and send the verification email. Check the inbox/spam folder, open the link and confirm that the profile shows Verified after refreshing. Request a password reset for the same controlled account and verify its reset link separately. Never share verification/reset tokens in screenshots or chat. Review the API error/support reference if sending fails. A successful SMTP submission proves server acceptance; receipt and functioning links must also be checked.
