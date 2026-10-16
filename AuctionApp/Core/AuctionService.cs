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

    public Auction? GetAuction(int id)
    {
        Auction? auction = _auctionPersistence.GetById(id);
        if (auction == null || auction.EndTime <= DateTime.Now)
        {
            return null;
        }
        return auction;
    }

    public void PlaceBid(int auctionId, string bidderId, int amount)
    {
        //Auction? auction = GetAuction(auctionId);
        Auction? auction = _auctionPersistence.GetAuctionWithHighestBid(auctionId);
        if (auction == null)
            throw new ArgumentException("Auction not found");

        if (auction.EndTime <= DateTime.Now)
            throw new ArgumentException("End Time must be in the future");

        if (auction.OwnerId == bidderId)
            throw new ArgumentException("You can't bid on your own auction");

        int highestBid = Math.Max(auction.StartPrice, auction.GetHighestBid() ?? auction.StartPrice);

        if (amount <= highestBid)
        {
            throw new ArgumentException($"Bid must be higher than {highestBid} kr");
        }

        Bid newBid = new Bid(bidderId, amount, DateTime.Now);
        _auctionPersistence.SaveBid(auctionId, newBid);
    }

    public List<Auction> GetAllOngoingAuctions()
    {
        return _auctionPersistence.GetAllOngoingAuctions();
    }

    public void UpdateDescription(string description, int auctionId, string userName)
    {
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description can't be null or empty");
        if(string.IsNullOrWhiteSpace(userName)) throw new ArgumentException("UserName can't be null or empty");
        
        Auction? auction = _auctionPersistence.GetAuctionWithoutBids(auctionId);
        if (auction == null ||  auction.EndTime <= DateTime.Now)
        {
            throw new ArgumentException("Auction not found");
        }

        if (!auction.IsOwnedBy(userName))
        {
            throw new UnauthorizedAccessException("You can only edit your own auctions");
        }
        
        _auctionPersistence.UpdateDescription(auctionId, description);
    }

    public List<Auction> GetActiveAuctionsByBidder(string userId)
    {
        return _auctionPersistence.GetActiveAuctionsByBidder(userId);
    }

    public List<Auction> GetWonAuctions(string userId)
    {
        return _auctionPersistence.GetWonAuctions(userId);
    }

    public Auction? GetAuctionWithoutBids(int auctionId)
    {
        Auction? auction = _auctionPersistence.GetAuctionWithoutBids(auctionId);
        if (auction == null || auction.EndTime <= DateTime.Now)
        {
            return null;
        }

        return auction;
    }

    public Auction? GetAuctionWithHighestBid(int auctionId)
    {
        Auction? auction = _auctionPersistence.GetAuctionWithHighestBid(auctionId);
        if (auction == null || auction.EndTime <= DateTime.Now)
        {
            return null;
        }

        return auction;
    }
}