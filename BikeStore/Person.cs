namespace BikeStore
{
    // Parent class for anyone with a name: AppUser (employee login),
    // and Customer if the team adopts it.
    public abstract class Person : BaseEntity
    {
        public const int MaxNameLength = 50;    // matches NVARCHAR(50) in the database

        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string? EmailAddress { get; set; }     // optional, can be null

        // Property (not a method) so it matches Customer.FullName
        public string FullName => (FirstName + " " + LastName).Trim();

        // Checks shared by every Person. Child classes call base.Validate()
        // first, then add their own checks.
        public override List<string> Validate()
        {
            List<string> errors = base.Validate();

            if (string.IsNullOrWhiteSpace(FirstName))
                errors.Add("First name is required.");
            else if (FirstName.Length > MaxNameLength)
                errors.Add("First name cannot be more than " + MaxNameLength + " characters.");

            if (string.IsNullOrWhiteSpace(LastName))
                errors.Add("Last name is required.");
            else if (LastName.Length > MaxNameLength)
                errors.Add("Last name cannot be more than " + MaxNameLength + " characters.");

            if (EmailAddress != null && EmailAddress.Length > MaxNameLength)
                errors.Add("Email cannot be more than " + MaxNameLength + " characters.");

            return errors;
        }
    }
}