namespace AuctionApp.Core.Interfaces;

public interface IAuctionService
{
    void CreateAuction(String name, String description, String ownerId, int startPrice, DateTime endTime);
    List<Auction> GetAllOngoingAuctions();
    
    void UpdateDescription(String description, int auctionId, string userName);
}