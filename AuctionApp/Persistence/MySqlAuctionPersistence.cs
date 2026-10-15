using AuctionApp.Core;
using AuctionApp.Core.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AuctionApp.Persistence;

public class MySqlAuctionPersistence : IAuctionPersistence
{
    private readonly AuctionDbContext _dbContext;
    private readonly IMapper _mapper;
    
    public MySqlAuctionPersistence(AuctionDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }
    public void Save(Auction auction)
    {
        AuctionDb adb = _mapper.Map<AuctionDb>(auction);
        _dbContext.Add(adb);
        _dbContext.SaveChanges();
    }
    
    public Auction? GetById(int id)
    {
        AuctionDb? auctionDb = _dbContext.AuctionDbs.Include(a => a.Bids.OrderByDescending(b => b.BidSize)).AsNoTracking().FirstOrDefault(a => a.Id == id);
        if (auctionDb == null)
            return null;

        Auction auction = _mapper.Map<Auction>(auctionDb);
        auction.Id = auctionDb.Id;

        return auction;
    }

    public void SaveBid(int auctionId, Bid bid)
    {
        BidDb bidDb = _mapper.Map<BidDb>(bid);
        bidDb.AuctionId = auctionId;

        _dbContext.BidDbs.Add(bidDb);
        _dbContext.SaveChanges();
    }

    public List<Auction> GetAllOngoingAuctions()
    {
        var auctionDbs = _dbContext.AuctionDbs.
            Where(a => a.EndTime > DateTime.Now).
            OrderBy(a => a.EndTime).
            Include(a => a.Bids.OrderByDescending(b => b.BidSize).Take(1)).
            ToList();
        
        List<Auction> result = new List<Auction>();

        foreach (AuctionDb adb in auctionDbs)
        {
            Auction auction = _mapper.Map<Auction>(adb);
            result.Add(auction);
        }
        
        return result;
    }

    public void UpdateDescription(int auctionId, string newDescription)
    {
        var auctionDb = _dbContext.AuctionDbs.Find(auctionId);
        if (auctionDb == null)
        {
            throw new ArgumentException("Auction not found");
        }
        auctionDb.AuctionDescription = newDescription;
        _dbContext.SaveChanges();
    }

    public List<Auction> GetActiveAuctionsByBidder(string userId)
    {
        List<AuctionDb> auctionDbs = _dbContext.AuctionDbs
            .Where(a => a.EndTime > DateTime.Now && a.Bids.Any(b => b.BidderId == userId))
            .OrderBy(a => a.EndTime)
            .Include(a => a.Bids.OrderByDescending(b => b.BidSize).Take(1))
            .ToList();

        List<Auction> auctions = new List<Auction>();
        foreach (AuctionDb auctionDb in auctionDbs)
        {
            Auction auction = _mapper.Map<Auction>(auctionDb);
            auction.Id = auctionDb.Id;
            auctions.Add(auction);
        }
        return auctions;
    }

    public List<Auction> GetWonAuctions(string userId)
    {
        List<AuctionDb> auctionDbs = _dbContext.AuctionDbs
            .Where(a => a.EndTime <= DateTime.Now && a.Bids.Any() && a.Bids.OrderByDescending(b => b.BidSize)
                .First().BidderId == userId)
            .OrderByDescending(a => a.EndTime).Include(a => a.Bids.OrderByDescending(b => b.BidSize).Take(1)).ToList();

        List<Auction> auctions = new List<Auction>();

        foreach (AuctionDb auctionDb in auctionDbs)
        {
            Auction auction = _mapper.Map<Auction>(auctionDb);
            auction.Id = auctionDb.Id;
            auctions.Add(auction);
        }
        return auctions;
    }
}