namespace APIVersoningDemo.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }

        //Only in v2
        public decimal? Price { get; set; }
        public string? Category { get; set; }
        public double? Discount { get; set; }
    }
}
