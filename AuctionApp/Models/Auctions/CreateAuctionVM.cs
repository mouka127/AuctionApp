using System.ComponentModel.DataAnnotations;

namespace AuctionApp.Models.Auctions;

public class CreateAuctionVM
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(128)]
    public string AuctionName { get; set; } = "";
    [Required(ErrorMessage = "Description is required")]
    [StringLength(128)]
    public string AuctionDescription { get; set; } = "";
    [Required(ErrorMessage = "Start Price is required")]
    public int StartPrice { get; set; }
    [Required(ErrorMessage = "End time is required")]
    [DataType(DataType.DateTime)]
    public DateTime EndTime { get; set; }
}