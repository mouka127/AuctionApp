using AuctionApp.Core.Interfaces;

namespace AuctionApp.Core;

public class AuctionService : IAuctionService
{
    private readonly IAuctionPersistence _auctionPersistence;

    public AuctionService(IAuctionPersistence auctionPersistence)
    {
        this._auctionPersistence = auctionPersistence;
    }
    
    public void CreateAuction(string name, string description, string ownerId, int startPrice)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name can't be null or empty");
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description can't be null or empty");
        if (string.IsNullOrWhiteSpace(ownerId)) throw new ArgumentException("OwnerId can't be null or empty");
        if (startPrice > 0 ) throw new ArgumentException("Start Price can't be negative");
        
        Auction auction = new Auction(name, description, ownerId, startPrice, DateTime.Now);
        _auctionPersistence.Save(auction);
    }
    
}