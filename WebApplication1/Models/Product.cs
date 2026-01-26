namespace WebApplication1.Models
{
    public class Product
    {
        public int p_id { get; set; }
        public string p_name { get; set; }
        public int price { get; set; }
        public int qty { get; set; }
        public DateTime dop { get; set; } = DateTime.Now;
        public int profit { get; set; }
        public int discount { get; set; }
    }
}
