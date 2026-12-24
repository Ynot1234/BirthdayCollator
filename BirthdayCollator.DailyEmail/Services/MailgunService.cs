using Microsoft.Extensions.Configuration;
using RestSharp;
using RestSharp.Authenticators;

namespace BirthdayCollator.DailyEmail.Services;

public sealed class MailgunService(IConfiguration config)
{
    public async Task<RestResponse> SendEmailAsync(
        string recipient,
        string subject,
        string html,
        CancellationToken ct = default)
    {
        string? apiKey = config["Mailgun:ApiKey"];
        string? domain = config["Mailgun:Domain"];
        string? baseUrl = config["Mailgun:BaseUrl"];

        if (string.IsNullOrWhiteSpace(apiKey) ||
            string.IsNullOrWhiteSpace(domain) ||
            string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new InvalidOperationException(
                "Mailgun configuration is missing.");
        }

        var options = new RestClientOptions(baseUrl)
        {
            Authenticator = new HttpBasicAuthenticator("api", apiKey)
        };

        using var client = new RestClient(options);

        var request = new RestRequest(
            $"/v3/{domain}/messages",
            Method.Post);

        request.AlwaysMultipartFormData = true;

        request.AddParameter(
            "from",
            $"BirthdayCollator <postmaster@{domain}>");

        request.AddParameter("to", recipient);
        request.AddParameter("subject", subject);
        request.AddParameter("html", html);

        return await client.ExecuteAsync(request, ct);
    }
}