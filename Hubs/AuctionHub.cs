using Microsoft.AspNetCore.SignalR;
using MyApp.Services;
using MyApp.Data;
using MyApp.Models;

namespace MyApp.Hubs;

public class AuctionHub : Hub
{
    private static decimal CurrentPrice = 1000;
    private static string LeadingBidder = "No bids yet";

    private static readonly SemaphoreSlim BidLock =
        new SemaphoreSlim(1, 1);

    private readonly AuctionTimerService _timerService;
    private readonly AuctionDbContext _context;

    public AuctionHub(
        AuctionTimerService timerService,
        AuctionDbContext context)
    {
        _timerService = timerService;
        _context = context;
    }

    public async Task JoinAuction(int auctionId)
    {
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            $"auction-{auctionId}");

        await Clients.Caller.SendAsync(
            "BidPlaced",
            LeadingBidder,
            CurrentPrice);
    }

    public async Task PlaceBid(
        int auctionId,
        string bidderName,
        decimal amount)
    {
        await BidLock.WaitAsync();

        try
        {
            // Auction bittiyse teklif kabul etme
            if (_timerService.IsFinished)
            {
                return;
            }

            // Minimum teklif artışı
            const decimal MinIncrement = 100;

            if (amount < CurrentPrice + MinIncrement)
            {
                return;
            }

            CurrentPrice = amount;
            LeadingBidder = bidderName;

            // Veritabanına kaydet
            var bid = new Bid
            {
                AuctionId = auctionId,
                BidderName = bidderName,
                Amount = amount,
                BidTime = DateTime.UtcNow
            };

            await _context.Bids.AddAsync(bid);
            await _context.SaveChangesAsync();

            // Son 30 saniyede teklif geldiyse süreyi uzat
            if (_timerService.GetRemainingSeconds() <= 30)
            {
                _timerService.ExtendAuction(30);
            }

            await Clients.Group($"auction-{auctionId}")
                .SendAsync(
                    "BidPlaced",
                    LeadingBidder,
                    CurrentPrice);
        }
        finally
        {
            BidLock.Release();
        }
    }
}