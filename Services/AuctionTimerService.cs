namespace MyApp.Services;

public class AuctionTimerService
{
    public DateTime EndTime { get; private set; }

    public bool IsFinished { get; private set; }

    public AuctionTimerService()
    {
        EndTime = DateTime.UtcNow.AddMinutes(5);
    }

    public int GetRemainingSeconds()
    {
        var remaining = EndTime - DateTime.UtcNow;

        if (remaining.TotalSeconds <= 0)
        {
            IsFinished = true;
            return 0;
        }

        return (int)remaining.TotalSeconds;
    }

    public void ExtendAuction(int seconds)
    {
        if (!IsFinished)
        {
            EndTime = EndTime.AddSeconds(seconds);
        }
    }
}