namespace AuctionApp.Models.Auctions;

public class BidVM
{
    public string BidderId { get; set; } = "";
    public int BidSize { get; set; }
    public DateTime BidTime { get; set; }
}