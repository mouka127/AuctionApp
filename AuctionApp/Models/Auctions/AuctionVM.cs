using System.ComponentModel.DataAnnotations;

namespace AuctionApp.Models.Auctions;

public class AuctionVM
{
    [ScaffoldColumn(false)]
    public int Id { get; set; }
    
    [Display(Name="Auction Name:")]
    public string AuctionName { get; set; } = "";
    
    [Display(Name="Start price (Kr): ")]
    public int StartPrice { get; set; }
    
    [Display(Name="End time: ")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
    public DateTime EndTime { get; set; }
    
    [Display(Name = "Highest bid (Kr): ")]
    public int? HighestBid { get; set; }
}