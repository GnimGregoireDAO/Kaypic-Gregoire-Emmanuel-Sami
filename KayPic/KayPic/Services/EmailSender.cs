using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace KayPic.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly ILogger<EmailSender> _logger;
        private readonly string? _sendGridKey;

        public EmailSender(IOptions<AuthMessageSenderOptions> optionsAccessor,
                           ILogger<EmailSender> logger)
        {
            Options = optionsAccessor.Value;
            _logger = logger;
            _sendGridKey = Options.SendGridKey;
        }

        public AuthMessageSenderOptions Options { get; }

        public async Task SendEmailAsync(string toEmail, string subject, string message)
        {
            if (string.IsNullOrEmpty(_sendGridKey))
            {
                _logger.LogWarning("⚠️ SendGrid API Key non configurée. Email non envoyé à {Email}. Sujet: {Subject}", toEmail, subject);
                _logger.LogInformation("📧 Contenu de l'email (HTML):\n{Message}", message);
                
                // Extraire le lien de confirmation
                var confirmLinkMatch = System.Text.RegularExpressions.Regex.Match(message, @"href='([^']+)'");
                if (confirmLinkMatch.Success)
                {
                    _logger.LogWarning("🔗 LIEN DE CONFIRMATION (copiez-collez dans votre navigateur) :\n{Link}", confirmLinkMatch.Groups[1].Value);
                }
                
                return;
            }
            
            await ExecuteAsync(_sendGridKey, subject, message, toEmail);
        }

        private async Task ExecuteAsync(string apiKey, string subject, string htmlMessage, string toEmail)
        {
            var client = new SendGridClient(apiKey);
            
            var msg = new SendGridMessage()
            {
                // ✅ Utiliser l'email vérifié dans SendGrid
                From = new EmailAddress("gnimdaoqc@gmail.com", "KayPick"),
                Subject = subject,
                PlainTextContent = System.Text.RegularExpressions.Regex.Replace(htmlMessage, "<.*?>", string.Empty),
                HtmlContent = htmlMessage
            };
            
            msg.AddTo(new EmailAddress(toEmail));
            
            // ✅ Configurer Reply-To selon SendGrid
            msg.SetReplyTo(new EmailAddress("daogregoire09@gmail.com", "KayPick Support"));

            // Désactiver le tracking des clics (meilleure pratique pour emails transactionnels)
            msg.SetClickTracking(false, false);
            msg.SetOpenTracking(false);
            
            try
            {
                var response = await client.SendEmailAsync(msg);
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("✅ Email envoyé avec succès à {Email}. Status: {Status}", toEmail, response.StatusCode);
                }
                else
                {
                    var body = await response.Body.ReadAsStringAsync();
                    _logger.LogError("❌ Échec d'envoi d'email à {Email}. Status: {Status}, Réponse: {Body}", 
                        toEmail, response.StatusCode, body);
                    
                    // Extraire et afficher le lien de confirmation même en cas d'échec
                    var confirmLinkMatch = System.Text.RegularExpressions.Regex.Match(htmlMessage, @"href='([^']+)'");
                    if (confirmLinkMatch.Success)
                    {
                        _logger.LogWarning("🔗 LIEN DE CONFIRMATION (en cas d'échec SendGrid) :\n{Link}", 
                            confirmLinkMatch.Groups[1].Value);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 Exception lors de l'envoi d'email à {Email}", toEmail);
                
                // Extraire et afficher le lien de confirmation même en cas d'exception
                var confirmLinkMatch = System.Text.RegularExpressions.Regex.Match(htmlMessage, @"href='([^']+)'");
                if (confirmLinkMatch.Success)
                {
                    _logger.LogWarning("🔗 LIEN DE CONFIRMATION (copier-coller ce lien) :\n{Link}", 
                        confirmLinkMatch.Groups[1].Value);
                }
                
                throw;
            }
        }
    }
}
