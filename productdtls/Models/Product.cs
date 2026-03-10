namespace productdtls.Models
{
    public class Product
    {
      
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public string Category { get; set; }
            public decimal UnitPrice { get; set; }
            public int StockQty { get; set; }
            public string Supplier { get; set; }
        }
    }

