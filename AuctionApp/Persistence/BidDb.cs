using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuctionApp.Persistence;

public class BidDb : BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required] 
    public string BidderId { get; set; } = "";
    
    [Required]
    public int BidSize { get; set; }
    
    [Required]
    [DataType(DataType.DateTime)]
    public DateTime BidTime { get; set; }

    [ForeignKey("AuctionId")] 
    public AuctionDb AuctionDb { get; set; } = null!;
    
    public int AuctionId { get; set; }
}