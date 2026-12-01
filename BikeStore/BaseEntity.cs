namespace BikeStore
{
    // Parent class for every data class (AppUser, Customer, Product, Order, ...)
    public abstract class BaseEntity
    {
        // When the record was last changed. Matches the ModifiedDate column.
        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        // True until the record has been saved to the database.
        // Lets a Save() method choose between INSERT and UPDATE.
        public bool IsNew { get; set; } = true;

        // Checks the object's own data. Returns a list of error messages;
        // an empty list means the data is valid.
        // Child classes override this and add their own checks.
        public virtual List<string> Validate()
        {
            return new List<string>();
        }
    }
}