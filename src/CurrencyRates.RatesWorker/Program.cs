using System.Text;
using CurrencyRates.RatesWorker.Clients;
using CurrencyRates.RatesWorker.Options;
using CurrencyRates.RatesWorker.Parsing;
using CurrencyRates.RatesWorker.Persistence;
using CurrencyRates.RatesWorker.Workers;
using Microsoft.EntityFrameworkCore;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddOptions<CbrSyncOptions>()
    .Bind(builder.Configuration.GetSection(CbrSyncOptions.SectionName))
    .Validate(options => !string.IsNullOrWhiteSpace(options.Url), "Cbr:Url is required.")
    .Validate(options => options.Interval > TimeSpan.Zero, "Cbr:Interval must be positive.")
    .ValidateOnStart();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

builder.Services.AddDbContext<WorkerDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddSingleton<CbrXmlParser>();
builder.Services.AddScoped<ICurrencyUpsertRepository, CurrencyUpsertRepository>();
builder.Services.AddHttpClient<CbrClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("CurrencyRates.RatesWorker/1.0");
});
builder.Services.AddHostedService<RatesSyncWorker>();

var host = builder.Build();
host.Run();
