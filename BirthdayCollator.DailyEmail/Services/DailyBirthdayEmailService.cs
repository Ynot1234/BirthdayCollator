using BirthdayCollator.Server.Services;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Text;

namespace BirthdayCollator.DailyEmail.Services;

public sealed class DailyBirthdayEmailService(
    BirthdayFetcher fetcher,
    MailgunService mailgun,
    IConfiguration config)
{
    public async Task SendDailyBirthdaysAsync(CancellationToken ct = default)
    {
        DateTime today = DateTime.Today;

        var people = await fetcher.GetBirthdays(
            today.Month,
            today.Day,
            false,
            ct);

       string cssPath = Path.Combine(
            AppContext.BaseDirectory,
            "Templates",
            "BirthdayEmail.css");

        string css = await File.ReadAllTextAsync(cssPath, ct);

        var html = new StringBuilder();

        html.Append($"""
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset="utf-8">
                <style>
                {css}
                </style>
            </head>
            <body>
                <h2>Birthdays for {today:MMMM d}</h2>
                <p class="birthday-count">
                    {people.Count} birthdays found.
                </p>
                <ol>
            """);

        foreach (var person in people)
        {
            string name = WebUtility.HtmlEncode(person.Name);
            string description = WebUtility.HtmlEncode(person.Description);
            string displayName = $"{name} ({person.BirthYear})";

            if (Uri.TryCreate(
                    person.Url,
                    UriKind.Absolute,
                    out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttps ||
                 uri.Scheme == Uri.UriSchemeHttp))
            {
                string url = WebUtility.HtmlEncode(uri.AbsoluteUri);

                displayName = $"""
                    <a href="{url}" class="birthday-link">
                        {displayName}
                    </a>
                    """;
            }

            html.Append($"""
                <li class="birthday-item">
                    <div class="birthday-name">
                        {displayName}
                    </div>
                    <div class="birthday-description">
                        {description}
                    </div>
                </li>
                """);
        }

        html.Append("""
                </ol>
            </body>
            </html>
            """);

        string recipient = config["Mailgun:TestRecipient"] ?? throw new InvalidOperationException("Mailgun test recipient is missing.");

        var response = await mailgun.SendEmailAsync(
            recipient,
            $"Today's Birthdays - {today:MMMM d}",
            html.ToString(),
            ct);

        if (!response.IsSuccessful)
        {
            throw new InvalidOperationException(
                $"Mailgun failed: {(int)response.StatusCode} - " +
                $"{response.Content ?? response.ErrorMessage}");
        }
    }
}