using AuctionApp.Core;
using AuctionApp.Core.Interfaces;
using AutoMapper;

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
}