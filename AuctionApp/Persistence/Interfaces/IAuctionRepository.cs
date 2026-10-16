namespace AuctionApp.Persistence.Interfaces;

public interface IAuctionRepository : IGenericRepository<AuctionDb>
{
    List<AuctionDb> GetAllOngoingAuctions();
    List<AuctionDb> GetBiddersActiveAuctions(string userId);
    List<AuctionDb> GetBiddersWonAuctions(string userId);
    AuctionDb? GetAuctionWithBids(int id);
    AuctionDb? GetAuctionWithHighestBid(int id);

}