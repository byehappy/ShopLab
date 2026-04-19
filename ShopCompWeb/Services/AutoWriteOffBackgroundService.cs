using Microsoft.Extensions.Options;

namespace ShopCompWeb.Services;

public sealed class AutoWriteOffOptions
{
    public int IntervalHours { get; set; } = 24;
    public bool Enabled { get; set; } = true;
}

public sealed class AutoWriteOffBackgroundService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<AutoWriteOffBackgroundService> _logger;
    private readonly AutoWriteOffOptions _options;

    public AutoWriteOffBackgroundService(
        IServiceProvider services,
        ILogger<AutoWriteOffBackgroundService> logger,
        IOptions<AutoWriteOffOptions> options)
    {
        _services = services;
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("Auto write-off background service is disabled.");
            return;
        }

        var interval = TimeSpan.FromHours(Math.Max(1, _options.IntervalHours));
        _logger.LogInformation("Auto write-off background service started. Interval: {Interval}", interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _services.CreateScope())
                {
                    var svc = scope.ServiceProvider.GetRequiredService<AutoWriteOffService>();
                    await svc.ApplyDemoRulesAsync(stoppingToken);
                }

                await Task.Delay(interval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Auto write-off iteration failed.");
            }
        }
    }
}
