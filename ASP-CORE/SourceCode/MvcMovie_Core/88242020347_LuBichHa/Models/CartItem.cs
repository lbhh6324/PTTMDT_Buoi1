namespace _88242020347_LuBichHa.Models;

public class CartItem
{
    public int MovieID { get; set; }
    public string Title { get; set; }
    public string PicturePath { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal Total => Price * Quantity;
}