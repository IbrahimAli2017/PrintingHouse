# Email Configuration Guide

## Overview
The password reset functionality now sends emails using SMTP. You need to configure your email settings in `appsettings.json` or `appsettings.Development.json`.

## Configuration

The `EmailSettings` section in `appsettings.json` contains:
- **SmtpServer**: The SMTP server address (e.g., smtp.gmail.com)
- **SmtpPort**: The SMTP port (e.g., 587 for TLS)
- **SenderEmail**: The email address that sends emails
- **SenderName**: Display name for emails (e.g., "Printing House")
- **UserName**: SMTP authentication username
- **Password**: SMTP authentication password
- **EnableSSL**: Whether to use SSL/TLS (usually true)

## Gmail Configuration

To use Gmail as your SMTP provider:

1. **Enable 2-Factor Authentication** on your Google account
2. **Generate an App Password**:
   - Go to https://myaccount.google.com/security
   - Navigate to "App passwords"
   - Select "Mail" and "Windows Computer"
   - Google will generate a 16-character password
3. **Update appsettings.json**:
   ```json
   "EmailSettings": {
	 "SmtpServer": "smtp.gmail.com",
	 "SmtpPort": "587",
	 "SenderEmail": "your-email@gmail.com",
	 "SenderName": "Printing House",
	 "UserName": "your-email@gmail.com",
	 "Password": "your-16-char-app-password",
	 "EnableSSL": "true"
   }
   ```

## Other SMTP Providers

### Outlook/Microsoft 365
```json
"EmailSettings": {
  "SmtpServer": "smtp.office365.com",
  "SmtpPort": "587",
  "SenderEmail": "your-email@outlook.com",
  "UserName": "your-email@outlook.com",
  "Password": "your-password",
  "EnableSSL": "true"
}
```

### SendGrid
```json
"EmailSettings": {
  "SmtpServer": "smtp.sendgrid.net",
  "SmtpPort": "587",
  "SenderEmail": "noreply@yoursite.com",
  "UserName": "apikey",
  "Password": "your-sendgrid-api-key",
  "EnableSSL": "true"
}
```

### Mailtrap (Testing)
```json
"EmailSettings": {
  "SmtpServer": "smtp.mailtrap.io",
  "SmtpPort": "465",
  "SenderEmail": "your-email@example.com",
  "UserName": "your-mailtrap-username",
  "Password": "your-mailtrap-password",
  "EnableSSL": "true"
}
```

## Implementation Details

### Files Modified/Created:
1. **PrintingHousePL/Services/Email/SmtpEmailSender.cs** - SMTP implementation of IEmailSender
2. **PrintingHousePL/Program.cs** - Registers SmtpEmailSender in DI container
3. **PrintingHousePL/Controllers/AccountController.cs** - Updated ForgotPassword action to send emails
4. **PrintingHousePL/appsettings.json** - Added EmailSettings configuration
5. **PrintingHousePL/appsettings.Development.json** - Development-specific email settings

### How It Works:
1. User requests a password reset via "Forgot Password" form
2. AuthenticationService generates a reset token
3. AccountController builds a callback URL with the reset token
4. SmtpEmailSender sends an HTML email with the reset link
5. User clicks the link to reset their password
6. Password is reset using the token from the URL

## Testing

1. Configure valid SMTP credentials in appsettings.json
2. Run the application
3. Go to Login page → "Forgot your password?"
4. Enter your email address
5. Check your email for the reset link
6. Click the link to reset your password

## Troubleshooting

### Email not sending
- Verify SMTP credentials are correct
- Check if your email provider requires app-specific passwords
- Ensure port 587 or 465 is not blocked by your firewall
- Check application logs for detailed error messages

### "Less secure app" error with Gmail
- Gmail now requires either:
  - 2FA + App Passwords (recommended)
  - OR use a service account with OAuth2

### Email received but link doesn't work
- Ensure `Request.Scheme` is correctly identifying as https in production
- For development, links will use http://localhost
