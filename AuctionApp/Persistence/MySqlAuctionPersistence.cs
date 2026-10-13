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
        AuctionDb? auctionDb = _dbContext.AuctionDbs.AsNoTracking().Include(a => a.Bids).FirstOrDefault(a => a.Id == id);
        if (auctionDb == null)
        {
            return null;
        }

        Auction auction = new Auction(
            auctionDb.AuctionName,
            auctionDb.AuctionDescription,
            auctionDb.OwnerId,
            auctionDb.StartPrice,
            auctionDb.EndTime
        );
        
        auction.Id = auctionDb.Id;

        foreach (BidDb bidDb in auctionDb.Bids )
        {
            Bid bid = new Bid(
                bidDb.BidderId,
                bidDb.BidSize,
                bidDb.BidTime
            );
            bid.Id = bidDb.Id;
            auction.AddBid(bid);
        }

        return auction;
    }

    public void SaveBid(int auctionId, Bid bid)
    {
        BidDb bidDb = new BidDb
        {
            AuctionId = auctionId,
            BidderId = bid.BidderId,
            BidSize = bid.BidSize,
            BidTime = bid.BidTime
        };

        _dbContext.BidDbs.Add(bidDb);
        _dbContext.SaveChanges();
    }

    public List<Auction> GetAllOngoingAuctions()
    {
        var auctionDbs = _dbContext.AuctionDbs.Where(a => a.EndTime > DateTime.Now).OrderBy(a => a.EndTime).ToList();
        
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
}