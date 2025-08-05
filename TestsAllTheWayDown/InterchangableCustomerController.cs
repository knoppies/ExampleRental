using ExampleRental.Controllers;
using ExampleRental.Model;
using Microsoft.AspNetCore.Mvc;

namespace TestsAllTheWayDown;

public class InterchangableCustomerControllerReal
{
    private CustomerController _controller;
    

    public InterchangableCustomerControllerReal(CustomerController controller)
    {
        _controller = controller;
    }

    public async Task<ActionResult<Customer>> GetCustomer(int id)
    {
        return await _controller.GetCustomer(id);
    }

    public async Task<ActionResult<IEnumerable<Customer>>> SearchCustomers(string person)
    {
        return await _controller.SearchCustomers(person);
    }

    
    public async Task<ActionResult<Customer>> CreateCustomer(Customer customer)
    {
        return await _controller.CreateCustomer(customer);
    }

    public async Task<IActionResult> UpdateCustomer(int id, Customer customer)
    {
        return await _controller.UpdateCustomer(id, customer);
    }
}