using System;

namespace BikeStore
{
    // One row of the SalesLT.Customer table.
    public class Customer
    {
        public int CustomerID { get; set; }          // 0 = new customer, not saved yet
        public string? Title { get; set; }
        public string FirstName { get; set; } = "";
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = "";
        public string? Suffix { get; set; }
        public string? CompanyName { get; set; }
        public string? EmailAddress { get; set; }
        public string? Phone { get; set; }
        public string? SalesPerson { get; set; }

        public bool IsNew => CustomerID == 0;

        public string FullName => (FirstName + " " + LastName).Trim();

        // Shown in the Results dropdown, e.g. "Smith, John (Bike World)"
        public override string ToString()
        {
            string name = LastName + ", " + FirstName;
            if (!string.IsNullOrWhiteSpace(CompanyName))
                name += " (" + CompanyName + ")";
            return name;
        }
    }
}
