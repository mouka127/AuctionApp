using AuctionApp.Core.Interfaces;

namespace AuctionApp.Core;

public class AuctionService : IAuctionService
{
    private readonly IAuctionPersistence _auctionPersistence;

    public AuctionService(IAuctionPersistence auctionPersistence)
    {
        _auctionPersistence = auctionPersistence;
    }
    
    public void CreateAuction(string name, string description, string ownerId, int startPrice, DateTime endTime)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name can't be null or empty");
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description can't be null or empty");
        if (string.IsNullOrWhiteSpace(ownerId)) throw new ArgumentException("OwnerId can't be null or empty");
        if (startPrice < 0 ) throw new ArgumentException("Start Price can't be negative");
        if (endTime <= DateTime.Now)  throw new ArgumentException("End Time must be in the future");
        
        Auction auction = new Auction(name, description, ownerId, startPrice, endTime);
        _auctionPersistence.Save(auction);
    }
    
    public List<Auction> GetAllOngoingAuctions()
    {
        return _auctionPersistence.GetAllOngoingAuctions();
    }

    public void UpdateDescription(string description, int auctionId, string userName)
    {
        
    }
}