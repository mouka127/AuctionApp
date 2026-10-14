namespace AuctionApp.Core;

public class Auction
{
    public int Id { get; set; }                   
    public string AuctionName { get; }
    public string AuctionDescription { get; set; }       
    public string OwnerId { get; }
    public int StartPrice { get; }
    public DateTime EndTime { get; }
    private List<Bid> _bids { get; } = new List<Bid>();
    public IEnumerable<Bid> Bids => _bids;

    public Auction(string auctionName, string auctionDescription, string ownerId, int startPrice, DateTime endTime)
    {
        AuctionName = auctionName;
        AuctionDescription = auctionDescription;
        OwnerId = ownerId;
        StartPrice = startPrice;
        EndTime = endTime;
        _bids = new List<Bid>();
    }

    public void AddBid(Bid bid)
    {
        _bids.Add(bid);
    }

    public bool IsOwnedBy(string user)
    {
        return OwnerId == user;
    }
    
    public int? GetHighestBid()
    {
        if (!_bids.Any())
        {
            return null;                    
        }
        return _bids.Max(b => b.BidSize);
    }
}