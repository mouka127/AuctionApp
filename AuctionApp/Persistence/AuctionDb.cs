using System.ComponentModel.DataAnnotations;

namespace AuctionApp.Persistence;

public class AuctionDb : BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(128)]
    public string AuctionName { get; set; } = "";

    [Required]
    [MaxLength(128)]
    public string AuctionDescription { get; set; } = "";

    [Required]
    public string OwnerId { get; set; } = "";

    [Required]
    public int StartPrice { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime EndTime { get; set; }
    
    // navigation property
    public List<BidDb> Bids { get; set; } = new List<BidDb>();
}