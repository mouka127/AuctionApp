using System.ComponentModel.DataAnnotations;

namespace AuctionApp.Persistence;

public class BaseEntity
{
    private int id;
    
    [Key]
    public int Id { get => id; set => id = value; }
}