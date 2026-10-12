namespace AuctionApp.Core;

public class Auction
{
    public int Id { get; set; }                   
    public string Name { get; }
    public string Description { get; set; }       
    public string OwnerId { get; }
    public int StartPrice { get; }
    public DateTime EndTime { get; }
    private List<Bid> _bids { get; } = new List<Bid>();
    public IEnumerable<Bid> Bids => _bids;

    public Auction(string name, string description, string ownerId, int startPrice, DateTime endTime)
    {
        Name = name;
        Description = description;
        OwnerId = ownerId;
        StartPrice = startPrice;
        EndTime = endTime;
        _bids = new List<Bid>();
    }

    public void AddBid(Bid bid)
    {
        _bids.Add(bid);
    }
}