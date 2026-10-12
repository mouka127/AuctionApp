using Microsoft.EntityFrameworkCore;

namespace AuctionApp.Persistence;

public class AuctionDbContext : DbContext
{
    public AuctionDbContext(DbContextOptions<AuctionDbContext> options) : base(options) { }
    
    public DbSet<BidDb> BidDbs { get; set; }
    public DbSet<AuctionDb> AuctionDbs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        AuctionDb adb = new AuctionDb
        {
            Id = -1,
            AuctionName = "Charizard ex",
            AuctionDescription = "Charizard ex from 151 collection",
            OwnerId = "seed-owner",
            StartPrice = 500,
            EndTime = new DateTime(2026, 12, 31, 20, 0, 0)
        };

        modelBuilder.Entity<AuctionDb>().HasData(adb);

        BidDb bdb = new BidDb
        {
            Id = -1,
            BidderId = "seed-bidder",
            BidSize = 600,
            BidTime = new DateTime(2026, 10, 11, 12, 0, 0),
            AuctionId = -1
        };
        modelBuilder.Entity<BidDb>().HasData(bdb);
    }
}