namespace _88242020347_LuBichHa.Models
{
    public class CartSummaryItemVm
    {
        public string Title { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public class CartSummaryVm
    {
        public int Count { get; set; }
        public decimal Total { get; set; }
        public List<CartSummaryItemVm> Items { get; set; } = new();
    }
}