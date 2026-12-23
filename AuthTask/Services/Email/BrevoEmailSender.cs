using Microsoft.Extensions.Options;

namespace AuthTask.Services.Email
{
    public class BrevoEmailSender: IEmailSender
    {
        private const string SendEndpoint = "v3/smtp/email";
        private readonly HttpClient client;
        private readonly BrevoOptions options;
        private readonly ILogger<BrevoEmailSender> logger;

        public BrevoEmailSender(HttpClient client, IOptions<BrevoOptions> options, ILogger<BrevoEmailSender> logger)
        {
            this.client = client;
            this.options = options.Value;
            this.logger = logger;
        }

        public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(options.ApiKey))
            {
                logger.LogWarning("Brevo key is not set. Email to {To}: {HtmlBody}", message.To, message.HtmlBody);
                return;
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, SendEndpoint);
            request.Headers.Add("api-key", options.ApiKey);
            request.Content = JsonContent.Create(new
            {
                sender = new { name = options.SenderName, email = options.SenderEmail },
                to = new[] {new {email = message.To, name = message.ToName}},
                subject = message.Subject,
                htmlContent = message.HtmlBody,
            });

            using var response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new InvalidOperationException($"Brevo returned {(int)response.StatusCode}: {body}");
            }
        }
    }
}
