using AuctionApp.Core;
namespace AuctionApp.Models.Auctions;

public class AuctionDetailsVM
{
    public string AuctionName { get; set; } = "";
    public string AuctionDescription { get; set; } = "";
    public string OwnerId { get; set; } = "";
    public int StartPrice { get; set; }
    public DateTime EndTime { get; set; }
    public IEnumerable<Bid> Bids { get; set; } = new List<Bid>();
}