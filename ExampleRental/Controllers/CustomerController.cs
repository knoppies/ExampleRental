using ExampleRental.Exceptions;
using Microsoft.AspNetCore.Mvc;
using ExampleRental.Model;

namespace ExampleRental.Controllers;

[ApiController]
[Route("[controller]")]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Customer>> GetCustomer(int id)
    {
        var customer = await _customerService.LoadCustomer(id);
        if (customer == null)
        {
            return NotFound("Customer not found.");
        }
        return Ok(customer);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Customer>>> SearchCustomers([FromQuery] string person)
    {
        var customers = await _customerService.LoadCustomers(person);
        return Ok(customers);
    }

    [HttpPost]
    public async Task<ActionResult<Customer>> CreateCustomer([FromBody] Customer customer)
    {
        await _customerService.CreateCustomer(customer);
        return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(int id, [FromBody] Customer customer)
    {
        if (id != customer.Id)
        {
            return BadRequest("Id in path and body do not match.");
        }

        try
        {
            await _customerService.UpdateCustomer(customer);
            return NoContent();
        }
        catch (EntityNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception)
        {
            return BadRequest();
        }
    }
}