namespace AuctionApp.Core.Interfaces;

public interface IAuctionService
{
    void CreateAuction(String name, String description, String ownerId, int startPrice, DateTime endTime);

    Auction? GetAuction(int id);
    void PlaceBid(int auctionId, string bidderId, int amount);

    List<Auction> GetAllOngoingAuctions();
    
    void UpdateDescription(String description, int auctionId, string userName);
    List<Auction> GetActiveAuctionsByBidder(string userId); 
    List<Auction> GetWonAuctions(string userId);
}