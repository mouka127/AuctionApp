namespace AuctionApp.Persistence.Interfaces;

public interface IBidRepository : IGenericRepository<BidDb>
{
    void SaveBid(int auctionId, BidDb bid);
}