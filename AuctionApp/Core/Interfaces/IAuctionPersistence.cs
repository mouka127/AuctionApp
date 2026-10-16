namespace AuctionApp.Core.Interfaces;

public interface IAuctionPersistence
{
    void Save(Auction auction);
    Auction? GetById(int id);
    Auction? GetAuctionWithHighestBid(int id);
    Auction? GetAuctionWithoutBids(int id);
    void SaveBid(int auctionId, Bid bid);
    List<Auction> GetAllOngoingAuctions();
    void UpdateDescription(int auctionId, string newDescription);
    List<Auction> GetActiveAuctionsByBidder(string userId);
    List<Auction> GetWonAuctions(string userId);
}