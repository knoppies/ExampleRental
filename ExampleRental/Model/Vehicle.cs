using ExampleRental.Extras;

namespace ExampleRental.Model;

public class Vehicle
{
    public int Id { get; set; }
    public string? LicensePlate { get; set; }
    public string? Colour { get; set; }
    public string? Model { get; set; }
    public string? Make { get; set; }
    public string? ModelCode { get; set; }
    public int? Year { get; set; }
    public decimal PricePerHour { get; set; }
    public decimal PricePerDay { get; set; }
    public decimal PricePerMonth { get; set; }

    public void Apply(Vehicle that)
    {
        LicensePlate = that.LicensePlate.DefaultIfNull(LicensePlate);
        Colour = that.Colour.DefaultIfNull(Colour);
        Model = that.Model.DefaultIfNull(Model);
        Make = that.Make.DefaultIfNull(Make);
        ModelCode = that.ModelCode.DefaultIfNull(ModelCode);
        Year = that.Year.DefaultIfNull(Year);
        PricePerHour = that.PricePerHour.DefaultIfNull(PricePerHour);
        PricePerDay = that.PricePerDay.DefaultIfNull(PricePerDay);
        PricePerMonth = that.PricePerMonth.DefaultIfNull(PricePerMonth);
    }
}