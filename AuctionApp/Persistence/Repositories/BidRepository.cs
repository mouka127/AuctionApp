using AuctionApp.Persistence.Interfaces;
namespace AuctionApp.Persistence.Repositories;

public class BidRepository : GenericRepository<BidDb>, IBidRepository
{
    public BidRepository(AuctionDbContext context) : base(context) { }

    public void SaveBid(int auctionId, BidDb bid)
    {
        bid.AuctionId = auctionId;
        _auctionDbContext.BidDbs.Add(bid);
        _auctionDbContext.SaveChanges();
    }
}