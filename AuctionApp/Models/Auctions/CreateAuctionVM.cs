using System.ComponentModel.DataAnnotations;

namespace AuctionApp.Models.Auctions;

public class CreateAuctionVM
{
    [Display(Name="Auction Name: ")]
    [Required(ErrorMessage = "Name is required")]
    [StringLength(128)]
    public string AuctionName { get; set; } = "";
    
    [Display(Name="Description: ")]
    [Required(ErrorMessage = "Description is required")]
    [StringLength(128)]
    public string AuctionDescription { get; set; } = "";
    
    [Required(ErrorMessage = "Start Price is required")]
    [Display(Name="Start Price: ")]
    public int StartPrice { get; set; }

    [Display(Name = "End Time: ")]
    [Required(ErrorMessage = "End time is required")]
    [DataType(DataType.DateTime)]
    public DateTime EndTime { get; set; } = DateTime.Now.AddDays(7);
}