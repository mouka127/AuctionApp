using AuctionApp.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuctionApp.Persistence.Repositories;

public class AuctionRepository : GenericRepository<AuctionDb>, IAuctionRepository
{
    public AuctionRepository(AuctionDbContext context) : base(context) { }

    public List<AuctionDb> GetAllOngoingAuctions()
    {
        return _auctionDbContext.AuctionDbs.
            Where(a => a.EndTime > DateTime.Now).
            OrderBy(a => a.EndTime).Include(a => a.Bids.OrderByDescending(b => b.BidSize).Take(1)).
            ToList();
    }

    public List<AuctionDb> GetBiddersActiveAuctions(string userId)
    {
        return _auctionDbContext.AuctionDbs.Where(a => a.EndTime > DateTime.Now && a.Bids.Any(b => b.BidderId == userId))
            .OrderBy(a => a.EndTime)
            .Include(a => a.Bids.OrderByDescending(b => b.BidSize).Take(1))
            .ToList();
    }

    public List<AuctionDb> GetBiddersWonAuctions(string userId)
    {
        return _auctionDbContext.AuctionDbs
            .Where(a => a.EndTime <= DateTime.Now && a.Bids.Any() && a.Bids.OrderByDescending(b => b.BidSize)
                .First().BidderId == userId)
            .OrderByDescending(a => a.EndTime).Include(a => a.Bids.OrderByDescending(b => b.BidSize).Take(1)).ToList();
    }

    public AuctionDb? GetBidsFromAuction(int id)
    {
        return _auctionDbContext.AuctionDbs
            .Include(a => a.Bids.OrderByDescending(b=>b.BidSize))
            .AsNoTracking()
            .FirstOrDefault(a => a.Id == id);
    }

    public AuctionDb? GetAuctionWithHighestBid(int id)
    {
        return _auctionDbContext.AuctionDbs
            .AsNoTracking()
            .Include(a=>a.Bids
                .OrderByDescending(b => b.BidSize)
                .Take(1))
            .FirstOrDefault(a => a.Id == id);
    }
}