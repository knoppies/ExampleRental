using ExampleRental.Context;
using ExampleRental.Model;
using System.Linq;
using ExampleRental.Exceptions;
using Microsoft.EntityFrameworkCore;
using ExampleRental.Extras;

namespace ExampleRental;

public class BookingService
{
    private BookingsDb _db;
    
    public BookingService(BookingsDb db)
    {
        _db = db;
    }

    public async Task CreateBooking(Booking booking)
    {
        await _db.Database.BeginTransactionAsync();
        _db.AddAsync(booking);
        await _db.SaveChangesAsync();
        await _db.Database.CommitTransactionAsync();
    }

    public async Task UpdateBooking(Booking booking, bool createIfNotFound = false)
    {
        await _db.Database.BeginTransactionAsync();
        var existingBooking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == booking.Id);
        if (existingBooking == null)
        {
            if (createIfNotFound)
            {
                await CreateBooking(booking);
            }
            else
            {
                throw new EntityNotFoundException(null, typeof(Booking).Name, $"Id = {booking.Id}");
            }
        }
        else
        {
            existingBooking.Apply(booking);
        }

        await _db.SaveChangesAsync();
        await _db.Database.CommitTransactionAsync();
    }

    public async Task<Booking?> LoadBooking(int bookingId)
    {
        return await _db.Bookings.FirstOrDefaultAsync(v => v.Id == bookingId);
    }

    public async Task<IEnumerable<Booking>> LoadBookings(string person, bool excludeCompleted = false)
    {
        var query = _db.Bookings.Join(_db.Customers, b =>b.CustomerId, c => c.Id, (b, c) => new Tuple<Booking, Customer>(b, c)).Where(bc => bc.Item2.FirstName.Contains(person));
        if (excludeCompleted)
        {
            query = query.Where(bc => bc.Item1.Status != BookingStatus.Completed && bc.Item1.Status != BookingStatus.Cancelled);
        }
        return await query.Select(bc => bc.Item1).ToListAsync();
    }

    public async Task<IEnumerable<Booking>> LoadBookings(DateTime date)
    {
        return await _db.Bookings.Where(b => b.StartDate == date).ToListAsync();
    }

    public async Task<IEnumerable<Booking>> LoadBookings(int vehicleId, int customerId)
    {
        return await _db.Bookings.Where(b => b.VehicleId == vehicleId && b.CustomerId == customerId).ToListAsync();
    }
}
