namespace BikeStore
{
    // One employee login: a row of the dbo.AppUser table.
    public class AppUser : Person
    {
        public const int MaxUserNameLength = 50;   // matches NVARCHAR(50)

        public int UserID { get; set; }
        public string UserName { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string PasswordSalt { get; set; } = "";
        public string Role { get; set; } = "Employee";

        // Hashes a new password and keeps only the hash and salt.
        public void SetPassword(string password)
        {
            (PasswordHash, PasswordSalt) = PasswordHasher.HashPassword(password);
        }

        // True if the typed password matches the stored hash.
        public bool CheckPassword(string password)
        {
            return PasswordHasher.VerifyPassword(password, PasswordHash, PasswordSalt);
        }

        // Person's checks (names, email), plus username and password checks.
        public override List<string> Validate()
        {
            List<string> errors = base.Validate();

            if (string.IsNullOrWhiteSpace(UserName))
                errors.Add("Username is required.");
            else if (UserName.Length > MaxUserNameLength)
                errors.Add("Username cannot be more than " + MaxUserNameLength + " characters.");
            else if (UserName.Contains(' '))
                errors.Add("Username cannot contain spaces.");

            if (string.IsNullOrEmpty(PasswordHash) || string.IsNullOrEmpty(PasswordSalt))
                errors.Add("A password must be set.");

            return errors;
        }
    }
}