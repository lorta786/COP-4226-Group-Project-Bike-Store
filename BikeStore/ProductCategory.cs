using System;

namespace BikeStore
{
    // One row of the SalesLT.ProductCategory table (fills the Category dropdown).
    public class ProductCategory
    {
        public int ProductCategoryID { get; set; }
        public string Name { get; set; } = "";

        public override string ToString() => Name;
    }

    // One row of the SalesLT.ProductModel table (fills the Model dropdown).
    public class ProductModel
    {
        public int ProductModelID { get; set; }
        public string Name { get; set; } = "";

        public override string ToString() => Name;
    }
}
