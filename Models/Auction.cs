namespace MyApp.Models;

public class Auction
{
    public int Id { get; set; }

    public int ArtworkId { get; set; }

    public decimal CurrentPrice { get; set; }

    public DateTime EndTime { get; set; }

    public bool IsFinished { get; set; }

    public Artwork? Artwork { get; set; }
}