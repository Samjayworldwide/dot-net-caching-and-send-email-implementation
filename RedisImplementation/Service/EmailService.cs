using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace RedisImplementation.Service;

public class EmailService : IEmailService
{
    public async Task<string> SendUsingSmtp()
    {
        var message = new MimeMessage();
        
        message.From.Add(new MailboxAddress("Samuel", "jayjay@yahoo.com"));
        
        message.To.Add(new MailboxAddress("", "mbanisisamuel@gmail.com"));
        
        message.Subject = "Testing sending email";
    
        message.Body = new TextPart("html")
        {
            Text = "THIS IS THE EMAIL BODY"
        };

        using var client = new SmtpClient();
        
        try
        {
            await client.ConnectAsync("smtp.mail.yahoo.com", 465, SecureSocketOptions.SslOnConnect);
            await client.AuthenticateAsync("jayjay@yahoo.com", "jgnsdnnandndnsn");
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        
            return "Email sent successfully";
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to send email: {ex.Message}", ex);
        }
    }
}