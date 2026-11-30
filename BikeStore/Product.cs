using System;

namespace BikeStore
{
    // One row of the SalesLT.Product table.
    public class Product
    {
        public int ProductID { get; set; }           // 0 = new product, not saved yet
        public string Name { get; set; } = "";
        public string ProductNumber { get; set; } = "";
        public string? Color { get; set; }
        public decimal StandardCost { get; set; }
        public decimal ListPrice { get; set; }
        public string? Size { get; set; }
        public decimal? Weight { get; set; }
        public int? ProductCategoryID { get; set; }
        public int? ProductModelID { get; set; }
        public DateTime SellStartDate { get; set; } = DateTime.Today;
        public DateTime? SellEndDate { get; set; }
        public DateTime? DiscontinuedDate { get; set; }

        public bool IsNew => ProductID == 0;

        // Shown in the Results dropdown, e.g. "Road-150 Red, 62 (BK-R93R-62)"
        public override string ToString()
        {
            return Name + " (" + ProductNumber + ")";
        }
    }
}
