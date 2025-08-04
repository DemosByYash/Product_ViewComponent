namespace Products_ViewComponent.Models
{
    public class Products
    {

        public int ProductId {get; set; }
        public string ProductName { get; set;}
        public string Description { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
        public bool IsFeatured { get; set; }
        public int Clicks { get; set; }
        public string ImageUrl { get; set; }
        public string Category { get; set; }

        public Products(int productid, string productname, string description, int quantity, double price, bool isfeatured, int clicks, string imageurl, string category) {
            
            ProductId = productid;
            ProductName = productname;
            Description = description;
            Quantity = quantity;
            Price = price;
            IsFeatured = isfeatured;
            Clicks = clicks;
            ImageUrl = imageurl;
            Category = category;
        }
    }
}
