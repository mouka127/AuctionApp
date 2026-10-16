using AuctionApp.Core;
using AuctionApp.Core.Interfaces;
using AuctionApp.Persistence.Interfaces;
using AutoMapper;

namespace AuctionApp.Persistence;

public class MySqlAuctionPersistence : IAuctionPersistence
{
    private readonly IMapper _mapper;
    private readonly IAuctionRepository _auctionRepo;
    private readonly IBidRepository _bidRepo;
    
    public MySqlAuctionPersistence(IMapper mapper, IAuctionRepository auctionRepo, IBidRepository bidRepo)
    {
        _bidRepo = bidRepo;
        _mapper = mapper;
        _auctionRepo = auctionRepo;
    }
    public void Save(Auction auction)
    {
        AuctionDb adb = _mapper.Map<AuctionDb>(auction);
        _auctionRepo.Add(adb);
    }
    
    public Auction? GetById(int id)
    {
        AuctionDb? auctionDb = _auctionRepo.GetAuctionWithBids(id);
        if (auctionDb == null)
        {
            return null;
        }
        return FromDbToAuction(auctionDb);
    }

    public Auction? GetAuctionWithHighestBid(int id)
    {
        AuctionDb? auctionDb = _auctionRepo.GetAuctionWithHighestBid(id);
        
        if (auctionDb == null)
        {
            return null;
        }
        return FromDbToAuction(auctionDb);
    }

    public Auction? GetAuctionWithoutBids(int id)
    {
        AuctionDb? auctionDb = _auctionRepo.GetById(id);
        if (auctionDb == null)
        {
            return null;
        }
        return FromDbToAuction(auctionDb);
    }

    public void SaveBid(int auctionId, Bid bid)
    {
        BidDb bidDb = _mapper.Map<BidDb>(bid);
        bidDb.AuctionId = auctionId;
        _bidRepo.Add(bidDb);
    }
    
    public List<Auction> GetAllOngoingAuctions()
    {
        var auctionDbs = _auctionRepo.GetAllOngoingAuctions();
        
        return FromListToAuctions(auctionDbs);
    }

    public void UpdateDescription(int auctionId, string newDescription)
    {
        var auctionDb = _auctionRepo.GetById(auctionId);
        if (auctionDb == null)
        {
            throw new ArgumentException("Auction not found");
        }
        auctionDb.AuctionDescription = newDescription;
        _auctionRepo.Update(auctionDb);
    }

    public List<Auction> GetActiveAuctionsByBidder(string userId)
    {
        List<AuctionDb> auctionDbs = _auctionRepo.GetBiddersActiveAuctions(userId);

        return FromListToAuctions(auctionDbs);
    }

    public List<Auction> GetWonAuctions(string userId)
    {
        List<AuctionDb> auctionDbs = _auctionRepo.GetBiddersWonAuctions(userId);

        return FromListToAuctions(auctionDbs);
    }

    private List<Auction> FromListToAuctions(List<AuctionDb> auctionDbs)
    {
        List<Auction> auctions = new List<Auction>();
        foreach (var auctionDb in auctionDbs)
        {   
            auctions.Add(FromDbToAuction(auctionDb));
        }

        return auctions;
    }

    private Auction FromDbToAuction(AuctionDb auctionDb)
    {
        Auction auction = _mapper.Map<Auction>(auctionDb);
        auction.Id = auctionDb.Id;
        
        return auction;
    }
}
