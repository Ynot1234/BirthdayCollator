using BirthdayCollator.DailyEmail.Services;
using BirthdayCollator.Server.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddUserSecrets(typeof(MailgunService).Assembly, optional: true);
builder.Services.AddBirthdayCollator();
builder.Services.AddScoped<MailgunService>();
builder.Services.AddScoped<DailyBirthdayEmailService>();

using var host = builder.Build();

using var scope = host.Services.CreateScope();

var emailService = scope.ServiceProvider.GetRequiredService<DailyBirthdayEmailService>();

await emailService.SendDailyBirthdaysAsync();