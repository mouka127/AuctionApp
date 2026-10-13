namespace AuctionApp.Core;

public class Bid
{
    public int Id { get; set; }
    public string BidderId { get; } = "";
    
    public int BidSize { get; }
    public DateTime BidTime { get; }
    
    public Bid(string bidderId, int bidSize, DateTime bidTime)
    {
        BidderId = bidderId;
        BidSize = bidSize;
        BidTime = bidTime;
    }
}