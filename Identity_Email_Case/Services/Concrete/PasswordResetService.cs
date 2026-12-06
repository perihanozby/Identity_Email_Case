using System.Net;
using System.Text;
using Identity_Email_Case.Entities;
using Identity_Email_Case.Options;
using Identity_Email_Case.Services.Abstract;
using Identity_Email_Case.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace Identity_Email_Case.Services.Concrete
{
    public class PasswordResetService
        : IPasswordResetService
    {
        private readonly UserManager<AppUser> _userManager;

        private readonly IEmailService _emailService;

        private readonly PasswordResetSettings _settings;

        private readonly ILogger<PasswordResetService> _logger;


        public PasswordResetService(
            UserManager<AppUser> userManager,
            IEmailService emailService,
            IOptions<PasswordResetSettings> settings,
            ILogger<PasswordResetService> logger)
        {
            _userManager = userManager;

            _emailService = emailService;

            _settings = settings.Value;

            _logger = logger;
        }


        // ==========================================
        // SEND PASSWORD RESET LINK
        // ==========================================

        public async Task SendPasswordResetLinkAsync(
            string email)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                email.Length > 256)
            {
                return;
            }

            try
            {
                var user = await _userManager
                    .FindByEmailAsync(email.Trim());

                if (user == null ||
                    !user.EmailConfirmed ||
                    string.IsNullOrWhiteSpace(user.Email))
                {
                    return;
                }

                // Generate Identity token

                var token = await _userManager
                    .GeneratePasswordResetTokenAsync(user);

                // Encode token for URL transport

                var encodedToken =
                    WebEncoders.Base64UrlEncode(
                        Encoding.UTF8.GetBytes(token));

                // Generate trusted reset URL

                var resetUrl = BuildResetUrl(
                    user.Id,
                    encodedToken);

                // Build email template

                var emailBody = BuildEmailTemplate(
                    user.Name,
                    resetUrl);

                // Send email

                await _emailService.SendEmailAsync(
                    user.Email,

                    "Postiva - Reset Your Password",

                    emailBody);
            }
            catch (Exception ex)
            {
                // Do not log the reset token or reset URL

                _logger.LogError(
                    "Password reset email could not be processed. " +
                    "Exception type: {ExceptionType}",
                    ex.GetType().Name);
            }
        }


        // ==========================================
        // VALIDATE RESET TOKEN
        // ==========================================

        public async Task<bool> ValidateResetTokenAsync(
            string userId,
            string encodedToken)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                userId.Length > 450)
            {
                return false;
            }

            if (!TryDecodeToken(
                encodedToken,
                out var token))
            {
                return false;
            }

            var user = await _userManager
                .FindByIdAsync(userId);

            if (user == null ||
                !user.EmailConfirmed)
            {
                return false;
            }

            return await _userManager.VerifyUserTokenAsync(
                user,

                _userManager.Options.Tokens
                    .PasswordResetTokenProvider,

                UserManager<AppUser>.ResetPasswordTokenPurpose,

                token);
        }


        // ==========================================
        // RESET PASSWORD
        // ==========================================

        public async Task<IdentityResult> ResetPasswordAsync(
            ResetPasswordViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.UserId) ||
                model.UserId.Length > 450)
            {
                return InvalidTokenResult();
            }

            if (!TryDecodeToken(
                model.Token,
                out var token))
            {
                return InvalidTokenResult();
            }

            if (string.IsNullOrWhiteSpace(model.Password) ||
                model.Password.Length < 8 ||
                model.Password.Length > 100)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "InvalidPassword",

                        Description =
                            "Password must be between 8 and 100 characters."
                    });
            }

            if (!string.Equals(
                model.Password,
                model.ConfirmPassword,
                StringComparison.Ordinal))
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "PasswordMismatch",

                        Description =
                            "Passwords do not match."
                    });
            }

            var user = await _userManager
                .FindByIdAsync(model.UserId);

            if (user == null ||
                !user.EmailConfirmed)
            {
                return InvalidTokenResult();
            }

            // Identity validates the token again
            // and updates the password hash.

            var result = await _userManager
                .ResetPasswordAsync(
                    user,
                    token,
                    model.Password);

            return result;
        }


        // ==========================================
        // BUILD RESET URL
        // ==========================================

        private string BuildResetUrl(
            string userId,
            string encodedToken)
        {
            if (!Uri.TryCreate(
                _settings.PublicBaseUrl,
                UriKind.Absolute,
                out var baseUri) ||

                baseUri.Scheme != Uri.UriSchemeHttps ||

                !string.IsNullOrEmpty(baseUri.UserInfo) ||

                !string.IsNullOrEmpty(baseUri.Query) ||

                !string.IsNullOrEmpty(baseUri.Fragment))
            {
                throw new InvalidOperationException(
                    "Password reset base URL is invalid.");
            }

            var resetPageUrl =
                baseUri.AbsoluteUri.TrimEnd('/') +

                "/PasswordReset/ResetPassword";

            var resetUrl = QueryHelpers.AddQueryString(
                resetPageUrl,

                new Dictionary<string, string?>
                {
                    ["userId"] = userId,

                    ["token"] = encodedToken
                });

            return resetUrl;
        }


        // ==========================================
        // DECODE TOKEN
        // ==========================================

        private static bool TryDecodeToken(
            string? encodedToken,
            out string token)
        {
            token = string.Empty;

            if (string.IsNullOrWhiteSpace(encodedToken) ||
                encodedToken.Length > 4096)
            {
                return false;
            }

            try
            {
                var tokenBytes =
                    WebEncoders.Base64UrlDecode(
                        encodedToken);

                token = Encoding.UTF8.GetString(
                    tokenBytes);

                return !string.IsNullOrWhiteSpace(token);
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }


        // ==========================================
        // INVALID TOKEN RESULT
        // ==========================================

        private static IdentityResult InvalidTokenResult()
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Code = "InvalidToken",

                    Description =
                        "This password reset link is invalid or has expired."
                });
        }


        // ==========================================
        // EMAIL TEMPLATE
        // ==========================================

        private static string BuildEmailTemplate(
            string name,
            string resetUrl)
        {
            var safeName = WebUtility.HtmlEncode(
                string.IsNullOrWhiteSpace(name)
                    ? "there"
                    : name);

            var safeUrl =
                WebUtility.HtmlEncode(resetUrl);

            var year = DateTime.UtcNow.Year;

            return $"""
                <!DOCTYPE html>
                <html lang="en">
                <head>
                    <meta charset="UTF-8">
                    <meta name="viewport"
                          content="width=device-width, initial-scale=1.0">
                </head>

                <body style="
                    margin:0;
                    padding:24px;
                    background-color:#F5F6FA;
                    font-family:Arial,sans-serif;
                    color:#19213D;">

                    <table role="presentation"
                           width="100%"
                           cellspacing="0"
                           cellpadding="0">

                        <tr>
                            <td align="center">

                                <table role="presentation"
                                       width="100%"
                                       cellspacing="0"
                                       cellpadding="0"
                                       style="
                                       max-width:560px;
                                       background:#FFFFFF;
                                       border:1px solid #E2E5ED;
                                       border-radius:16px;">

                                    <tr>
                                        <td style="padding:32px;">

                                            <div style="
                                                font-size:26px;
                                                font-weight:bold;
                                                color:#3448A5;">

                                                Postiva

                                            </div>

                                            <p style="
                                                color:#757683;
                                                font-size:12px;">

                                                Your inbox. Simplified.

                                            </p>

                                            <hr style="
                                                border:0;
                                                border-top:1px solid #E2E5ED;
                                                margin:24px 0;">

                                            <h1 style="
                                                font-size:24px;
                                                margin-bottom:20px;">

                                                Reset your password

                                            </h1>

                                            <p>Hello {safeName},</p>

                                            <p style="line-height:1.7;">

                                                We received a request to
                                                reset the password for
                                                your Postiva account.

                                            </p>

                                            <p style="line-height:1.7;">

                                                Click the button below
                                                to create a new password.

                                            </p>

                                            <div style="
                                                text-align:center;
                                                margin:30px 0;">

                                                <a href="{safeUrl}"
                                                   style="
                                                   display:inline-block;
                                                   background:#3448A5;
                                                   color:#FFFFFF;
                                                   text-decoration:none;
                                                   padding:14px 28px;
                                                   border-radius:8px;
                                                   font-weight:bold;">

                                                    Reset Password

                                                </a>

                                            </div>

                                            <div style="
                                                background:#EEF0FF;
                                                padding:16px;
                                                border-radius:8px;
                                                font-size:13px;
                                                line-height:1.6;">

                                                This password reset link
                                                expires in 30 minutes.

                                            </div>

                                            <p style="
                                                font-size:13px;
                                                color:#757683;
                                                line-height:1.7;">

                                                If you did not request
                                                a password reset, you
                                                can safely ignore
                                                this email.

                                            </p>

                                            <hr style="
                                                border:0;
                                                border-top:1px solid #E2E5ED;
                                                margin:24px 0;">

                                            <p style="
                                                font-size:11px;
                                                color:#757683;
                                                text-align:center;">

                                                &copy; {year} Postiva.
                                                All rights reserved.

                                            </p>

                                        </td>
                                    </tr>

                                </table>

                            </td>
                        </tr>

                    </table>

                </body>
                </html>
                """;
        }
    }
}