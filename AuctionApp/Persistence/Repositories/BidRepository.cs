using AuctionApp.Persistence.Interfaces;
namespace AuctionApp.Persistence.Repositories;

public class BidRepository : GenericRepository<BidDb>, IBidRepository
{
    public BidRepository(AuctionDbContext context) : base(context) { }
    
}