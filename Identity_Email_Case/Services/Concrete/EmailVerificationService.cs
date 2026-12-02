
using Identity_Email_Case.Context;
using Identity_Email_Case.Entities;
using Identity_Email_Case.Options;
using Identity_Email_Case.Services.Abstract;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Data;
using System.Net;
using Identity_Email_Case.Enums;
using Microsoft.AspNetCore.Identity;

namespace Identity_Email_Case.Services.Concrete
{
    public class EmailVerificationService
        : IEmailVerificationService
    {
        private readonly EmailContext _context;
        private readonly IVerificationCodeService _codeService;
        private readonly IEmailService _emailService;
        private readonly VerificationCodeSettings _settings;
        private readonly ILogger<EmailVerificationService> _logger;
        private readonly UserManager<AppUser> _userManager;

        public EmailVerificationService(
            EmailContext context,
            IVerificationCodeService codeService,
            IEmailService emailService,
            IOptions<VerificationCodeSettings> settings,
            ILogger<EmailVerificationService> logger,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _codeService = codeService;
            _emailService = emailService;
            _settings = settings.Value;
            _logger = logger;
            _userManager = userManager;
        }

        public async Task<bool> SendVerificationCodeAsync(
            AppUser user)
        {
            if (user.EmailConfirmed ||
                string.IsNullOrWhiteSpace(user.Email))
            {
                return false;
            }

            var now = DateTime.UtcNow;

            string code;

            // Database operations
            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var lastCode =
                    await _context.EmailVerificationCodes
                        .Where(x => x.UserId == user.Id)
                        .OrderByDescending(x => x.CreatedDate)
                        .ThenByDescending(
                            x => x.EmailVerificationCodeId)
                        .FirstOrDefaultAsync();

                if (lastCode != null &&
                    lastCode.CreatedDate.AddSeconds(
                        _settings.ResendCooldownSeconds) > now)
                {
                    return false;
                }

                var previousCodes =
                    await _context.EmailVerificationCodes
                        .Where(x => x.UserId == user.Id &&
                                    !x.IsUsed)
                        .ToListAsync();

                foreach (var previousCode in previousCodes)
                {
                    previousCode.IsUsed = true;
                }

                code = _codeService.GenerateCode();

                var verificationCode = new EmailVerificationCode
                {
                    UserId = user.Id,

                    CodeHash = _codeService.HashCode(
                        user.Id, code),

                    CreatedDate = now,

                    ExpirationDate = now.AddMinutes(
                        _settings.ExpirationMinutes),

                    IsUsed = false,

                    AttemptCount = 0
                };

                await _context.EmailVerificationCodes
                    .AddAsync(verificationCode);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Verification code could not be saved.");

                return false;
            }

            // Email operations
            try
            {
                var htmlBody = CreateEmailTemplate(
                    user.Name, code);

                await _emailService.SendEmailAsync(
                    user.Email,
                    "Postiva - Verify Your Email Address",
                    htmlBody);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Verification email could not be sent.");

                return false;
            }
        }

        private string CreateEmailTemplate(
            string name,
            string code)
        {
            var safeName = WebUtility.HtmlEncode(name);

            return $"""
                <!DOCTYPE html>
                <html lang="en">
                <head>
                    <meta charset="utf-8">
                    <meta name="viewport"
                          content="width=device-width,
                          initial-scale=1.0">
                </head>

                <body style="margin:0;padding:0;
                    background-color:#F7F8FC;
                    font-family:Arial,sans-serif;">

                    <table role="presentation"
                           width="100%"
                           cellspacing="0"
                           cellpadding="0"
                           style="background:#F7F8FC;">

                        <tr>
                            <td align="center"
                                style="padding:32px 12px;">

                                <table role="presentation"
                                       width="100%"
                                       cellspacing="0"
                                       cellpadding="0"
                                       style="max-width:560px;
                                       background:#FFFFFF;
                                       border-radius:12px;
                                       overflow:hidden;">

                                    <tr>
                                        <td align="center"
                                            style="background:#3448A5;
                                            padding:32px;
                                            color:#FFFFFF;">

                                            <h1 style="margin:0;
                                                font-size:30px;">
                                                Postiva
                                            </h1>

                                            <p style="font-size:12px;
                                                color:#D9DFFF;">
                                                Your conversations,
                                                beautifully organized.
                                            </p>

                                        </td>
                                    </tr>

                                    <tr>
                                        <td style="padding:32px;
                                            color:#19213D;">

                                            <h2 style="text-align:center;
                                                font-size:24px;">
                                                Verify your email address
                                            </h2>

                                            <p>Hi {safeName},</p>

                                            <p style="color:#6B7280;
                                                line-height:1.7;">
                                                Welcome to Postiva!
                                                Use the verification code
                                                below to complete your
                                                registration.
                                            </p>

                                            <div style="background:#EEF0FF;
                                                border-radius:10px;
                                                padding:24px 12px;
                                                text-align:center;
                                                margin:28px 0;">

                                                <p style="font-size:11px;
                                                    color:#6B7280;
                                                    letter-spacing:2px;">
                                                    VERIFICATION CODE
                                                </p>

                                                <strong style="font-size:32px;
                                                    letter-spacing:8px;
                                                    color:#3448A5;">
                                                    {code}
                                                </strong>

                                            </div>

                                            <p style="text-align:center;
                                                color:#6B7280;
                                                font-size:13px;">
                                                This code expires in
                                                {_settings.ExpirationMinutes}
                                                minutes.
                                            </p>

                                            <hr style="border:0;
                                                border-top:1px solid #DDE1EB;
                                                margin:28px 0;">

                                            <p style="font-size:13px;
                                                color:#6B7280;
                                                line-height:1.7;">
                                                If you did not create a
                                                Postiva account, you can
                                                safely ignore this email.
                                            </p>

                                            <p>
                                                Best regards,<br>
                                                <strong>
                                                    The Postiva Team
                                                </strong>
                                            </p>

                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="center"
                                            style="background:#F1F3F9;
                                            padding:20px;
                                            font-size:11px;
                                            color:#6B7280;">

                                            &copy; {DateTime.UtcNow.Year}
                                            Postiva. All rights reserved.

                                            <br><br>

                                            This is an automated email.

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


        public async Task<EmailVerificationResult> VerifyCodeAsync(
            string userId,
            string code)
        {
            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var user = await _userManager.FindByIdAsync(userId);

                if (user == null)
                {
                    return EmailVerificationResult.UserNotFound;
                }

                if (user.EmailConfirmed)
                {
                    return EmailVerificationResult.AlreadyVerified;
                }

                var verificationCode =
                    await _context.EmailVerificationCodes
                        .Where(x => x.UserId == userId)
                        .OrderByDescending(x => x.CreatedDate)
                        .ThenByDescending(x => x.EmailVerificationCodeId)
                        .FirstOrDefaultAsync();

                if (verificationCode == null)
                {
                    return EmailVerificationResult.CodeNotFound;
                }

                if (verificationCode.AttemptCount >= _settings.MaxAttempts)
                {
                    return EmailVerificationResult.MaxAttemptsExceeded;
                }

                if (verificationCode.IsUsed)
                {
                    return EmailVerificationResult.CodeAlreadyUsed;
                }

                if (verificationCode.ExpirationDate <= DateTime.UtcNow)
                {
                    return EmailVerificationResult.CodeExpired;
                }

                var isValid = _codeService.VerifyHash(
                    userId,
                    code,
                    verificationCode.CodeHash);

                if (!isValid)
                {
                    verificationCode.AttemptCount++;

                    if (verificationCode.AttemptCount >= _settings.MaxAttempts)
                    {
                        verificationCode.IsUsed = true;
                    }

                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    if (verificationCode.AttemptCount >= _settings.MaxAttempts)
                    {
                        return EmailVerificationResult.MaxAttemptsExceeded;
                    }

                    return EmailVerificationResult.InvalidCode;
                }

                verificationCode.IsUsed = true;

                user.EmailConfirmed = true;

                var result = await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    return EmailVerificationResult.Failed;
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return EmailVerificationResult.Success;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Email verification failed.");

                return EmailVerificationResult.Failed;
            }
        }

    }
}
