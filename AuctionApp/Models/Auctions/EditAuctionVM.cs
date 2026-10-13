using System.ComponentModel.DataAnnotations;

namespace AuctionApp.Models.Auctions;

public class EditAuctionVM
{
    public int Id { get; set; }

    [Display(Name = "Name")]
    public string AuctionName { get; set; } = "";

    [Required(ErrorMessage = "Description is required")]
    [StringLength(128)]
    [Display(Name = "Description")]
    public string AuctionDescription { get; set; } = "";
}