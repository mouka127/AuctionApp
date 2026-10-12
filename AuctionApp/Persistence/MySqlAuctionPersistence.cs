using AuctionApp.Core;
using AuctionApp.Core.Interfaces;

namespace AuctionApp.Persistence;

public class MySqlAuctionPersistence : IAuctionPersistence
{
    private readonly AuctionDbContext _context;
    
    public MySqlAuctionPersistence(AuctionDbContext context)
    {
        _context = context;
    }
    public void Save(Auction auction)
    {
        var db = new AuctionDb
        {
            AuctionName = auction.Name,
            AuctionDescription = auction.Description,
            OwnerId = auction.OwnerId,
            StartPrice = auction.StartPrice,
            EndTime = auction.EndTime
        };

        _context.AuctionDbs.Add(db);
        _context.SaveChanges();
    }
}