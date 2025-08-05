using ExampleRental.Context;
using ExampleRental.Model;
using ExampleRental.Context;
using ExampleRental.Model;
using System.Linq;
using ExampleRental.Exceptions;
using Microsoft.EntityFrameworkCore;
using ExampleRental.Extras;

namespace ExampleRental;

public interface ICustomerService
{
    Task CreateCustomer(Customer customer);
    Task<Customer?> LoadCustomer(int customerId);
    Task<IEnumerable<Customer>> LoadCustomers(string person);
    Task UpdateCustomer(Customer newValues, bool createIfNotFound = false);
}

public class CustomerService : ICustomerService
{
    private readonly BookingsDb _db;
    public CustomerService(BookingsDb db)
    {
        _db = db;
    }

    public async Task CreateCustomer(Customer customer)
    {
        await _db.Database.BeginTransactionAsync();
        await _db.AddAsync(customer);
        await _db.SaveChangesAsync();
        await _db.Database.CommitTransactionAsync();
    }

    public async Task<Customer?> LoadCustomer(int customerId)
    {
        return await _db.Customers.FirstOrDefaultAsync(v => v.Id == customerId);
    }
    
    public async Task<IEnumerable<Customer>> LoadCustomers(string person)
    {
        return await _db.Customers.Where(c => c.FirstName.Contains(person) || c.LastName.Contains(person)).ToListAsync();
    }

    public async Task UpdateCustomer(Customer newValues, bool createIfNotFound = false)
    {
        if (_db.Database.CurrentTransaction == null)
        {
            await _db.Database.BeginTransactionAsync();
        }

        var existingCustomer = await _db.Customers.FirstOrDefaultAsync(b => b.Id == newValues.Id);
        if (existingCustomer == null)
        {
            if (createIfNotFound)
            {
                await CreateCustomer(newValues);
            }
            else
            {
                throw new EntityNotFoundException(null, typeof(Customer).Name, $"Id = {newValues.Id}");
            }
        }
        else
        {
            existingCustomer.Apply(newValues);
        }
        await _db.SaveChangesAsync();
        await _db.Database.CommitTransactionAsync();
    }
}

public class VehicleService
{
    private readonly BookingsDb _db;
    public VehicleService(BookingsDb db)
    {
        _db = db;
    }

    public async Task CreateVehicle(Vehicle vehicle)
    {
        await _db.Database.BeginTransactionAsync();
        await _db.AddAsync(vehicle);
        await _db.SaveChangesAsync();
        await _db.Database.CommitTransactionAsync();
    }

    public async Task<Vehicle?> LoadVehicle(int vehicleId)
    {
        return await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == vehicleId);
    }

    public async Task<IEnumerable<Vehicle>> LoadVehicles(string make = null, string model = null)
    {
        IQueryable<Vehicle> linq = _db.Vehicles;
        if (!string.IsNullOrWhiteSpace(make))
        {
            linq = linq.Where(v => v.Make.Contains(make)); 
        }

        if (!string.IsNullOrWhiteSpace(model))
        {
            linq = linq.Where(v => v.Model.Contains(model));
        }

        return await linq.ToListAsync();
    }

    public async Task UpdateVehicle(Vehicle newValues, bool createIfNotFound = false)
    {
        await _db.Database.BeginTransactionAsync();
        var existingVehicle = await _db.Vehicles.FirstOrDefaultAsync(b => b.Id == newValues.Id);
        if (existingVehicle == null)
        {
            if (createIfNotFound)
            {
                await CreateVehicle(newValues);
            }
            else
            {
                throw new Exception("Booking not found"); //TODO: 404
            }
        }
        else
        {
            existingVehicle.Apply(newValues);
        }
        await _db.SaveChangesAsync();
        await _db.Database.CommitTransactionAsync();
    }
}