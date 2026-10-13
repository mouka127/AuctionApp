namespace AuctionApp.Core.Interfaces;

public interface IAuctionPersistence
{
    void Save(Auction auction);
    List<Auction> GetAllOngoingAuctions();
}