namespace AuctionApp.Core.Interfaces;

public interface IAuctionService
{
    void CreateAuction(String name, String description, String ownerId, int startPrice, DateTime endTime);
    Auction? GetAuction(int id);
    void PlaceBid(int auctionId, string bidderId, int amount);
}