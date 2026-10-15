using System.ComponentModel.DataAnnotations;

namespace AuctionApp.Models.Auctions;

public class PlaceBidVM
{
    public int AuctionId { get; set; }

    [Display(Name = "Auction")]
    public string AuctionName { get; set; } = "";       

    [Display(Name = "Current price (Kr)")]
    public int CurrentPrice { get; set; }               

    [Required(ErrorMessage = "Enter an amount")]
    [Range(1, int.MaxValue, ErrorMessage = "Amount must be positive")]
    [Display(Name = "Your bid (Kr)")]
    public int Amount { get; set; }
    public bool HasBids { get; set; }                           
}