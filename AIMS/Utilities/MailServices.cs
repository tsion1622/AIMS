using Hangfire;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MimeKit;
using RazorEngineCore;
using AIMS.Models;
using AIMS.ViewModels;
using System.Data;
using System.Linq.Dynamic.Core;
using System.Text;

namespace AIMS.Utilities;

public class MailService
{
    private readonly MailSettings _mailSettings;
    private readonly AIMSContext _context;
    private readonly AppConfig _appConfig;

    public MailService(IOptions<MailSettings> mailSettings, AIMSContext context, IOptions<AppConfig> appConfig/*, IWebHostEnvironment env*/)
    {
        _mailSettings = mailSettings.Value;
        _context = context;
        _appConfig = appConfig.Value;
    }
    public async Task<bool> SendWithAttachmentsAsync(MailRequest mailData, bool isError)
    {
        try
        {
            // Initialize a new instance of the MimeKit.MimeMessage class
            var mail = new MimeMessage();

            #region Sender / Receiver
            // Sender
            mail.From.Add(new MailboxAddress(_mailSettings.DisplayName, mailData.From ?? _mailSettings.Mail));
            mail.Sender = new MailboxAddress(mailData.DisplayName ?? _mailSettings.DisplayName, mailData.From ?? _mailSettings.Mail);

            // Receiver
            if (isError)
            {
                var recrs = new List<string>();
                recrs.AddRange(_mailSettings.SystemErrorReciver.Split(','));
                mailData.To = recrs;
            }
            foreach (string mailAddress in mailData.To)
                mail.To.Add(MailboxAddress.Parse(mailAddress));

            // Set Reply to if specified in mail data
            if (!string.IsNullOrEmpty(mailData.ReplyTo))
                mail.ReplyTo.Add(new MailboxAddress(mailData.ReplyToName, mailData.ReplyTo));

            // BCC
            // Check if a BCC was supplied in the request
            if (mailData.Bcc != null)
            {
                // Get only addresses where value is not null or with whitespace. x = value of address
                foreach (string mailAddress in mailData.Bcc.Where(x => !string.IsNullOrWhiteSpace(x)))
                    mail.Bcc.Add(MailboxAddress.Parse(mailAddress.Trim()));
            }

            // CC
            // Check if a CC address was supplied in the request
            if (mailData.Cc != null)
            {
                foreach (string mailAddress in mailData.Cc.Where(x => !string.IsNullOrWhiteSpace(x)))
                    mail.Cc.Add(MailboxAddress.Parse(mailAddress.Trim()));
            }
            #endregion

            #region Content

            // Add Content to Mime Message
            var body = new BodyBuilder();
            mail.Subject = mailData.Subject;

            // Check if we got any attachments and add the to the builder for our message
            //if (mailData.Attachments != null)
            //{
            //    byte[] attachmentFileByteArray;
            //    foreach (IFormFile attachment in mailData.Attachments)
            //    {
            //        if (attachment.Length > 0)
            //        {
            //            using (MemoryStream memoryStream = new MemoryStream())
            //            {
            //                attachment.CopyTo(memoryStream);
            //                attachmentFileByteArray = memoryStream.ToArray();
            //            }
            //            body.Attachments.Add(attachment.FileName, attachmentFileByteArray, ContentType.Parse(attachment.ContentType));
            //        }
            //    }
            //}
            //body.HtmlBody = mailData.Body;
            body.HtmlBody = GetEmailTemplate("template", mailData);
            mail.Body = body.ToMessageBody();

            #endregion

            #region Send Mail

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
            return true;
            #endregion

        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> SendAsync(MailRequest mailData, bool isError)
    {
        try
        {
            var mail = new MimeMessage();

            #region Sender / Receiver
            // Sender
            mail.From.Add(new MailboxAddress(_mailSettings.DisplayName, mailData.From ?? _mailSettings.Mail));
            mail.Sender = new MailboxAddress(mailData.DisplayName ?? _mailSettings.DisplayName, mailData.From ?? _mailSettings.Mail);

            // Receiver
            if (isError)
            {
                var recrs = new List<string>();
                recrs.AddRange(_mailSettings.SystemErrorReciver.Split(','));
                mailData.To = recrs;
            }
            foreach (string mailAddress in mailData.To)
                mail.To.Add(MailboxAddress.Parse(mailAddress));

            // Set Reply to if specified in mail data
            if (!string.IsNullOrEmpty(mailData.ReplyTo))
                mail.ReplyTo.Add(new MailboxAddress(mailData.ReplyToName, mailData.ReplyTo));

            // BCC
            // Check if a BCC was supplied in the request
            if (mailData.Bcc != null)
            {
                // Get only addresses where value is not null or with whitespace. x = value of address
                foreach (string mailAddress in mailData.Bcc.Where(x => !string.IsNullOrWhiteSpace(x)))
                    mail.Bcc.Add(MailboxAddress.Parse(mailAddress.Trim()));
            }

            // CC
            // Check if a CC address was supplied in the request
            if (mailData.Cc != null)
            {
                foreach (string mailAddress in mailData.Cc.Where(x => !string.IsNullOrWhiteSpace(x)))
                    mail.Cc.Add(MailboxAddress.Parse(mailAddress.Trim()));
            }
            #endregion

            #region Content

            // Add Content to Mime Message
            var body = new BodyBuilder();
            mail.Subject = mailData.Subject;
            body.HtmlBody = GetEmailTemplate("template", mailData);
            mail.Body = body.ToMessageBody();

            #endregion

            #region Send Mail

            var host = _mailSettings.Host;
            var port = _mailSettings.Port;
            var emailAddress = _mailSettings.Mail;
            var password = _mailSettings.Password;

            using var smtp = new SmtpClient();
            smtp.CheckCertificateRevocation = false;
            await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(emailAddress, password);
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);

            return true;
            #endregion

        }
        catch (Exception)
        {
            throw;
        }
    }

    public string GetEmailTemplate<T>(string emailTemplate, T emailTemplateModel)
    {
        string mailTemplate = LoadTemplate(emailTemplate);
        IRazorEngine razorEngine = new RazorEngine();
        IRazorEngineCompiledTemplate modifiedMailTemplate = razorEngine.Compile(mailTemplate);
        return modifiedMailTemplate.Run(emailTemplateModel);
    }

    public string LoadTemplate(string emailTemplate)
    {
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string templateDir = Path.Combine(baseDir, "MailTemplates");
        string templatePath = Path.Combine(templateDir, $"{emailTemplate}.cshtml");
        using FileStream fileStream = new FileStream(templatePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using StreamReader streamReader = new(fileStream, Encoding.Default);
        string mailTemplate = streamReader.ReadToEnd();
        streamReader.Close();
        return mailTemplate;
    }

    [AutomaticRetry(Attempts = 2)]
    public async Task ConfirmUser(int uprId)
    {
        string btnStyle = "target='_blank' style='font-size: 16px; font-family: Helvetica, Arial, sans-serif; font-weight: normal; color: #ffffff; text-decoration: none; background-color: #48CFAD; border-top: 7px solid #48CFAD; border-bottom: 7px solid #48CFAD; border-left: 25px solid #48CFAD; border-right: 25px solid #48CFAD; border-radius: 3px; -webkit-border-radius: 3px; -moz-border-radius: 3px; display: inline-block;'";
        MailRequest email = new MailRequest();
        var upr = _context.UserPasswordResets
        .Include(x => x.User).ThenInclude(x => x.UserEmails)
        .FirstOrDefault(x => x.Id == uprId);
        List<string> emailsTo = new List<string>();
        emailsTo.Add(upr.User.Email);
        email.To = emailsTo;
        email.FullName =$"{upr.User.Employee.FirstName} {upr.User.Employee.MiddleName}" ;
        email.Body = @"<p>Dear User,</p>
						<p>Your account has been successfully activated. Please use the information below to log in. <strong>Note:</strong> This link will expire in <strong>48 hours</strong>, so be sure to use your verification code as soon as possible.</p>
						<p><strong>Username:</strong> <b>" + upr.User.UserName + @"</b></p>
						<p>For security reasons, you are required to set a new password for your account. Click the button below to create your new password:</p>
						<p>
						  <a " + btnStyle + " href='" + _appConfig.SiteUrl + "/Home/ResetPassword/" + upr.Token + "?verification_code=" + upr.VerificationCode + @"'>
							<button style='padding: 10px 20px; background-color: #007bff; color: white; border: none; border-radius: 4px; cursor: pointer;'>
								 Create New Password &rarr;
							</button>
						  </a>
						</p>
						<p>If you did not request this activation, please ignore this email.</p>
						<p>Best regards,<br/>The Support Team</p>";

        email.Subject = "Setup Your Account";
        email.Notice = "Please don't forget to change your password regularly.";
        await SendAsync(email, false);
    }

    [AutomaticRetry(Attempts = 2)]
    public async Task ForgotPassword(int uprId)
    {
        string btnStyle = "target='_blank' style='font-size: 16px; font-family: Helvetica, Arial, sans-serif; font-weight: normal; color: #ffffff; text-decoration: none; background-color: #48CFAD; border-top: 7px solid #48CFAD; border-bottom: 7px solid #48CFAD; border-left: 25px solid #48CFAD; border-right: 25px solid #48CFAD; border-radius: 3px; -webkit-border-radius: 3px; -moz-border-radius: 3px; display: inline-block;'";

        var upr = _context.UserPasswordResets
            .Include(x => x.User).ThenInclude(x => x.UserEmails)
            .FirstOrDefault(x => x.Id == uprId);
        MailRequest email = new MailRequest();
        email.FullName = $"{upr.User.Employee.FirstName} {upr.User.Employee.MiddleName}";
        List<string> emailsTo = new List<string>();
        emailsTo.Add(upr.User.Email);
        email.To = emailsTo;
        email.Body = "You are receiving this email because we received a password reset request for your account." +
                     "<br/>" +
                     "Click the link below to set a new password.<br /><br /> <a " + btnStyle + " href='" + _appConfig.SiteUrl + "/Home/ResetPassword/" + upr.Token + "?verification_code=" + upr.VerificationCode + "'>" +
                     "Reset Password &rarr;</a><br />";
        email.Subject = "Remember your password";
        email.Notice = "If you did not request a password reset, no further action is required.";

        await SendAsync(email, false);
    }

    [AutomaticRetry(Attempts = 2)]
    public async Task PasswordChanged(int userId)
    {
        var upr = _context.Users.Find(userId);
        MailRequest email = new MailRequest();
        List<string> emailsTo = new List<string>();
        emailsTo.Add(upr.Email);
        email.To = emailsTo;
        email.FullName = $"{upr.Employee.FirstName} {upr.Employee.MiddleName}";
        email.Body = "This is to notify you that recently you have changed your password.";
        email.Subject = "Your password is changed";
        email.Notice = "If you did not change your password, contact the system administrator as soon as possible.";
        await SendAsync(email, false);
    }

    public async Task crackAttempt(int id)
    {
        var upr = _context.Users
            .Include(x => x.UserEmails)
            .FirstOrDefault(x => x.Id == id);
        MailRequest email = new MailRequest();
        List<string> emailsTo = new List<string>();
        emailsTo.Add(upr.Email);
        email.To = emailsTo;
        email.FullName = $"{upr.Employee.FirstName} {upr.Employee.MiddleName}";
        email.Body = "You are receiving this email because we have detected multiple login attempt on your account." +
                    "<br /><br /> If you continue to try this login with wrong password, your account will be blocked for some minutes.<br />";
        email.Subject = "WARNING, Multiple Login attempt";
        email.Notice = "If you did not try multiple times with wrong password, contact the system administrator as soon as possible.";
        await SendAsync(email, false);
    }

    [AutomaticRetry(Attempts = 2)]
    public async Task sendVerification(int userId, string vrcode)
    {
        var upr = _context.Users
           .Include(x => x.UserEmails)
           .FirstOrDefault(x => x.Id == userId);
        MailRequest email = new MailRequest();
        List<string> emailsTo = new List<string>();
        emailsTo.Add(upr.Email);
        email.To = emailsTo;
        email.FullName = $"{upr.Employee.FirstName} {upr.Employee.MiddleName}";
        email.Body = "You have accessed your account from differnt location or new version of browser. Please find your verification code below." +
                    "<h1 style='background: #00466a;width: max-content;padding: 0 10px;color: #fff;border-radius: 4px;'>" + vrcode + "</h1>";
        email.Subject = "New LogIn";
        email.Notice = "If you did not try to login to the system, contact the system administrator as soon as possible.";

        await SendAsync(email, false);
    }

    [AutomaticRetry(Attempts = 2)]
    public async Task sendEmailChanged(int userId, string oldEmail)
    {
        var upr = _context.Users
             .Include(x => x.UserEmails)
             .FirstOrDefault(x => x.Id == userId);

        MailRequest email = new MailRequest();
        List<string> emailsTo = new List<string>();
        emailsTo.Add(upr.Email);
        email.To = emailsTo;
        email.FullName = $"{upr.Employee.FirstName} {upr.Employee.MiddleName}";
        email.Body = "You have successfully changed your password." +
             "<table border='1' bordercolor='black'  class='' style='border-collapse: collapse;table-layout: fixed;' role='presentation'><tbody><tr role='navigation'><td bgcolor='##182E45' width='137' align='left' valign='top' class='' style='width:137px;font-family: Arial, Helvetica, sans-serif;font-size:13px;padding-top:10px;padding-bottom:5px;padding-left:15px;border-collapse:collapse;mso-table-lspace:0;mso-table-rspace:0;color:#ffffff; font-weight:bold;'>Old Email</td><td bgcolor='##182E45' width='137' align='left' valign='top' class='' style='width:137px;font-family: Arial, Helvetica, sans-serif;font-size:13px;padding-top:10px;padding-bottom:5px;padding-left:15px;border-collapse:collapse;mso-table-lspace:0;mso-table-rspace:0;color:#ffffff; font-weight:bold;'>New Email</td></tr><tr role='navigation'><td bgcolor='#f7f7f7' width='277' align='left' valign='top' class='' style='width:277px;font-family: Arial, Helvetica, sans-serif;font-size:13px;padding-top:10px;padding-bottom:5px;padding-left:15px;border-collapse:collapse;mso-table-lspace:0;mso-table-rspace:0;font-family: sans-serif;font-size:14px;line-height:20px;mso-line-height-rule:exactly;text-align:left;vertical-align:top;'>" + oldEmail + "</td><td bgcolor='#f7f7f7' width='277' align='left' valign='top' class='' style='width:277px;font-family: Arial, Helvetica, sans-serif;font-size:13px;padding-top:10px;padding-bottom:5px;padding-left:15px;border-collapse:collapse;mso-table-lspace:0;mso-table-rspace:0;font-family: sans-serif;font-size:14px;line-height:20px;mso-line-height-rule:exactly;text-align:left;vertical-align:top;'>" + upr.Email + "</td></tr></tbody></table>";
        email.Subject = "Email Changed";
        email.Notice = "All communications will be redirected to the new email " + upr.Email;
        await SendAsync(email, false);
    }
}