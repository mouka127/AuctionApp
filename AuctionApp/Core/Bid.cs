namespace AuctionApp.Core;

public class Bid
{
    public int Id { get; set; }
    public string BidderId { get; set; } = "";
    public int Amount { get; set; }
    public DateTime BidTime { get; set; }
    
    public Bid(string bidderId, int amount, DateTime bidTime)
    {
        this.BidderId = bidderId;
        this.Amount = amount;
        this.BidTime = bidTime;
    }
}