using ExampleRental.Extras;

namespace ExampleRental.Model;

public class Customer
{
    public int Id { get; set; }
    
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? LicenseNumber { get; set; }

    public bool CanMakeBooking()
    {
        return !string.IsNullOrWhiteSpace(FirstName)
               && !string.IsNullOrWhiteSpace(LastName) 
               && (!string.IsNullOrWhiteSpace(Email) || !string.IsNullOrWhiteSpace(Phone))
               && !string.IsNullOrWhiteSpace(LicenseNumber);
    }

    public void Apply(Customer newValues)
    {
        FirstName = newValues.FirstName.DefaultIfNull(FirstName);
        LastName = newValues.LastName.DefaultIfNull(LastName);
        Email = newValues.Email.DefaultIfNull(Email);
        Phone = newValues.Phone.DefaultIfNull(Phone);
        Address = newValues.Address.DefaultIfNull(Address);
        LicenseNumber = newValues.LicenseNumber.DefaultIfNull(LicenseNumber);
    }
}