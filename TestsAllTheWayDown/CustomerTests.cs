using System.Collections;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using ExampleRental;
using ExampleRental.Context;
using ExampleRental.Controllers;
using ExampleRental.Model;

namespace TestsAllTheWayDown;

public class TestEnvironment()
{
    
}

//TODO: swap this out for a DI framework
public class LazyBag
{
    public IInterchangableCustomerService CustomerService { get; set; }
    public InterchangableCustomerControllerReal CustomerController { get; set; }
}

public class InterchangeableFactory{
    public Func<InterchangeableContext> Instantiate { get; }
    
    public InterchangeableFactory(Func<InterchangeableContext> factoryCreate)
    {
        Instantiate = factoryCreate;
    }
}

public class InterchangeableContext
{
    public InterchangeableContext(IInterchangableCustomerService customerService, InterchangableCustomerControllerReal customerController)
    {
        CustomerService = customerService;
        CustomerController = customerController;
    }

    //TODO: could make these lazy, but need to figure out the DI of reusing the service in the controller factoryMethod
    public IInterchangableCustomerService CustomerService { get; }
    public InterchangableCustomerControllerReal CustomerController { get; }
}


[TestClass, TestCategory("Integration")]
public class SubcCustomerTests : CustomerTests
{
    [TestInitialize]
    public void Setup()
    {
        _factory = new InterchangeableFactory(() =>
        {
            //TODO: turn this into DI
            CustomerService realService = new CustomerService(new BookingsDb());
            CustomerController realController = new CustomerController(realService);
            IInterchangableCustomerService service = new InterchangeableCustomerServiceReal(realService);
            InterchangableCustomerControllerReal controller = new InterchangableCustomerControllerReal(realController);
            return new InterchangeableContext(service, controller);
        });
    }
}

[TestClass, TestCategory("Unit")]
public class UnitCustomerTests : CustomerTests
{
    [TestInitialize]
    public void Setup()
    {
        _factory = new InterchangeableFactory(() =>
        {
            //TODO: turn this into DI
            IInterchangableCustomerService service = new InterchangeableCustomerServiceFake();
            var controllerWithFakeService = new CustomerController(service.CustomerService);
            InterchangableCustomerControllerReal controller = new InterchangableCustomerControllerReal(controllerWithFakeService);
            return new InterchangeableContext(service, controller);
        });
    }
}

//TODO: Child classes should have attributes for unit/controller/http/integration test type
[TestClass]
public abstract class CustomerTests
{
    protected InterchangeableFactory _factory;

    public TestContext TestContext { get; set; }

    [TestMethod]
    public async Task CreateCustomer_ReturnsCreatedAtAction()
    {
        var ctx = _factory.Instantiate();
        // Arrange
        var customer = new Customer
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            Phone = "123-456-7890",
            LicenseNumber = "DL123456"
        };

        ctx.CustomerService.SetupCreateCustomer();

        // Act
        var result = await ctx.CustomerController.CreateCustomer(customer);

        // Assert
        var createdAtActionResult = result.Result as CreatedAtActionResult;
        Assert.IsNotNull(createdAtActionResult);
        Assert.AreEqual(nameof(ctx.CustomerController.GetCustomer), createdAtActionResult.ActionName);
        Assert.IsTrue(ctx.CustomerService.EnsureCreateCustomerCalled(customer));
        Assert.IsNotNull(createdAtActionResult.RouteValues["id"]);
        var returnedObject = createdAtActionResult.Value as Customer;
        AssertCustomersAreEqual(customer, returnedObject);
    }

    private void AssertCustomersAreEqual(Customer? expected, Customer? actual)
    {
        if (expected == null && actual == null)
        {
            return;
        }
        Assert.IsNotNull(expected, "Expected actual customer to be null, but it was not.");;
        Assert.IsNotNull(actual, "Actual customer should not be null");
        Assert.AreEqual(expected.Id, actual.Id, "Id mismatch");
        Assert.AreEqual(expected.FirstName, actual.FirstName, "FirstName mismatch");
        Assert.AreEqual(expected.LastName, actual.LastName, "LastName mismatch");
        Assert.AreEqual(expected.Email, actual.Email, "Email mismatch");
        Assert.AreEqual(expected.Phone, actual.Phone, "Phone mismatch");
        Assert.AreEqual(expected.Address, actual.Address, "Address mismatch");
        Assert.AreEqual(expected.LicenseNumber, actual.LicenseNumber, "LicenseNumber mismatch");
    }
    
    [TestMethod]
    public async Task GetCustomer_WithValidId_ReturnsOkWithCustomer()
    {
        var ctx = _factory.Instantiate();
        // Arrange
        var customerId = 1;
        var customer = new Customer { Id = customerId, FirstName = "John", LastName = "Doe" };

        ctx.CustomerService.SetupLoadCustomer(customerId, customer);

        // Act
        var result = await ctx.CustomerController.GetCustomer(customerId);

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult.StatusCode);
        Assert.AreEqual(customer, okResult.Value);
    }

    [TestMethod]
    public async Task GetCustomer_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var ctx = _factory.Instantiate();
        var customerId = 999;
        ctx.CustomerService.SetupLoadCustomer(customerId, null);

        // Act
        var result = await ctx.CustomerController.GetCustomer(customerId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task SearchCustomers_ReturnsOkWithCustomers()
    {
        // Arrange
        var ctx = _factory.Instantiate();
        string uniqueName = Guid.NewGuid().ToString();
        var searchTerm = "John";
        var customers = new List<Customer>
        {
            new Customer { FirstName = uniqueName, LastName = "Doe" },
            new Customer { FirstName = "John", LastName = uniqueName }
        };

        ctx.CustomerService.SetupSearchCustomers(uniqueName, customers);

        // Act
        var result = await ctx.CustomerController.SearchCustomers(uniqueName);

        // Assert
        var httpResponse = result.Result as ObjectResult;
        Assert.IsNotNull(httpResponse);
        Assert.AreEqual(200, httpResponse.StatusCode);
        
        var returnedCollection = httpResponse.Value as IEnumerable<Customer>;
        // First Customer
        AssertCustomersAreEqual(customers.Single(i => i.LastName == "Doe"), returnedCollection.Single(i => i.LastName == "Doe"));
        // Second Customer
        AssertCustomersAreEqual(customers.Single(i => i.FirstName == "John"), returnedCollection.Single(i => i.FirstName == "John"));
    }

    [TestMethod]
    public async Task UpdateCustomer_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var ctx = _factory.Instantiate();
        var customerId = 1;
        var customer = new Customer { Id = customerId, FirstName = "John", LastName = "Doe" };

        ctx.CustomerService.SetupUpdateCustomer(null, false);

        // Act
        var result = await ctx.CustomerController.UpdateCustomer(customerId, customer);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        Assert.IsTrue(ctx.CustomerService.EnsureUpdateCustomerCalled(customer, false));
    }

    [TestMethod]
    public async Task UpdateCustomer_WithMismatchedId_ReturnsBadRequest()
    {
        // Arrange
        var ctx = _factory.Instantiate();
        var customerId = 1;
        var customer = new Customer { Id = 2, FirstName = "John", LastName = "Doe" };

        // Act
        var result = await ctx.CustomerController.UpdateCustomer(customerId, customer);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task UpdateCustomer_WithNonExistentCustomer_ReturnsNotFound()
    {
        // Arrange
        var ctx = _factory.Instantiate();
        var customerId = 999;
        var customer = new Customer { Id = customerId, FirstName = "John", LastName = "Doe" };

        ctx.CustomerService.SetupUpdateCustomerThrowsException(customer, false, new Exception("Customer not found"));

        // Act
        var result = await ctx.CustomerController.UpdateCustomer(customerId, customer);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public void CustomerCanMakeBookingWithoutNameReturnsFalse()
    {
        // Arrange
        var ctx = _factory.Instantiate();
        var customer = new Customer
        {
            Id = 1,
            Email = "invalid@example.com",
            Phone = "123-456-7890",
            LicenseNumber = "DL123456"
        };

        // Act & Assert
        Assert.IsFalse(customer.CanMakeBooking(), "Customer without a name should not be able to make a booking");
    }
}