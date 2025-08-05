using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ExampleRental.Extras;

namespace ExampleRental.Model;

public class Booking
{
    public int Id { get; set; }
    
    [Required]
    public DateTime StartDate { get; set; }
    
    [Required]
    public DateTime EndDate { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal TotalPrice { get; set; }
    
    public BookingStatus Status { get; set; }
    
    public int CustomerId { get; set; }
    public Customer Customer { get; set; }
    
    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; }
    
    public ICollection<BookingExtra> Extras { get; set; }

    public void Apply(Booking newValues, bool deep = false)
    {
        if (newValues == null)
        {
            return;
        }
        StartDate = newValues.StartDate.DefaultIfNull(StartDate);
        EndDate = newValues.EndDate.DefaultIfNull(EndDate);
        TotalPrice = newValues.TotalPrice.DefaultIfNull(TotalPrice);
        Status = newValues.Status.DefaultIfNull(Status);
        CustomerId = newValues.CustomerId.DefaultIfNull(CustomerId);
        VehicleId = newValues.VehicleId.DefaultIfNull(VehicleId);
        if (newValues.Extras != null && newValues.Extras.Any())
        {
            Extras.Clear();
            foreach(var item in newValues.Extras) {
                Extras.Add(item);
            }
        }

        if (deep)
        {
            Customer.Apply(newValues.Customer);
            Vehicle.Apply(newValues.Vehicle);
        }
    }
}

public enum BookingStatus
{
    Pending,
    Confirmed,
    Active,
    Completed,
    Cancelled
}