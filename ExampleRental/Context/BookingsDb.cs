using ExampleRental.Model;

namespace ExampleRental.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

public class BookingsDb : DbContext
{
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<BookingExtra> BookingExtras { get; set; }

    public string DbPath { get; }

    public BookingsDb()
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        DbPath = System.IO.Path.Join(path, "Rental.db");
    }

    // The following configures EF to create a Sqlite database file in the
    // special "local" folder for your platform.
    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");
}