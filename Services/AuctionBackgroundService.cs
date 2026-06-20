using Microsoft.AspNetCore.SignalR;
using MyApp.Hubs;

namespace MyApp.Services;

public class AuctionBackgroundService : BackgroundService
{
    private readonly IHubContext<AuctionHub> _hubContext;
    private readonly AuctionTimerService _timerService;

    public AuctionBackgroundService(
        IHubContext<AuctionHub> hubContext,
        AuctionTimerService timerService)
    {
        _hubContext = hubContext;
        _timerService = timerService;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            int remainingSeconds =
                _timerService.GetRemainingSeconds();

            await _hubContext.Clients.All.SendAsync(
                "TimerUpdated",
                remainingSeconds,
                cancellationToken: stoppingToken);

            await Task.Delay(
                1000,
                stoppingToken);
        }
    }
}