/*using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Threading.Tasks;
using System.Collections.Generic;
using ExampleRental;
using ExampleRental.Controllers;
using ExampleRental.Model;
using System;

namespace TestsAllTheWayDown;

[TestClass]
public sealed class CustomerControllerTests
{
    private Mock<CustomerService> _mockCustomerService;
    private CustomerController _controller;

    [TestInitialize]
    public void Setup()
    {
        _mockCustomerService = new Mock<CustomerService>();
        _controller = new CustomerController(_mockCustomerService.Object);
    }

    #region GetCustomer Tests

    [TestMethod]
    public async Task GetCustomer_WithValidId_ReturnsOkWithCustomer()
    {
        // Arrange
        var customerId = 1;
        var customer = new Customer { Id = customerId, FirstName = "John", LastName = "Doe" };

        _mockCustomerService.Setup(s => s.LoadCustomer(customerId))
            .ReturnsAsync(customer);

        // Act
        var result = await _controller.GetCustomer(customerId);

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
        var customerId = 999;
        _mockCustomerService.Setup(s => s.LoadCustomer(customerId))
            .ReturnsAsync((Customer)null);

        // Act
        var result = await _controller.GetCustomer(customerId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    #endregion

    #region SearchCustomers Tests

    [TestMethod]
    public async Task SearchCustomers_ReturnsOkWithCustomers()
    {
        // Arrange
        var searchTerm = "John";
        var customers = new List<Customer>
        {
            new Customer { Id = 1, FirstName = "John", LastName = "Doe" },
            new Customer { Id = 2, FirstName = "John", LastName = "Smith" }
        };

        _mockCustomerService.Setup(s => s.LoadCustomers(searchTerm))
            .ReturnsAsync(customers);

        // Act
        var result = await _controller.SearchCustomers(searchTerm);

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult.StatusCode);
        CollectionAssert.AreEqual(customers, (ICollection)okResult.Value);
    }

    [TestMethod]
    public async Task SearchCustomers_WithNoResults_ReturnsEmptyCollection()
    {
        // Arrange
        var searchTerm = "NonExistentName";
        var emptyList = new List<Customer>();

        _mockCustomerService.Setup(s => s.LoadCustomers(searchTerm))
            .ReturnsAsync(emptyList);

        // Act
        var result = await _controller.SearchCustomers(searchTerm);

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var returnedCollection = okResult.Value as IEnumerable<Customer>;
        Assert.IsNotNull(returnedCollection);
        Assert.IsFalse(returnedCollection.Any());
    }

    #endregion

    #region CreateCustomer Tests

    [TestMethod]
    public async Task CreateCustomer_ReturnsCreatedAtActionWithCustomer()
    {
        // Arrange
        var customer = new Customer
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            Phone = "123-456-7890",
            LicenseNumber = "DL123456"
        };

        _mockCustomerService.Setup(s => s.CreateCustomer(It.IsAny<Customer>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.CreateCustomer(customer);

        // Assert
        var createdAtActionResult = result.Result as CreatedAtActionResult;
        Assert.IsNotNull(createdAtActionResult);
        Assert.AreEqual(nameof(_controller.GetCustomer), createdAtActionResult.ActionName);
        Assert.AreEqual(customer, createdAtActionResult.Value);
        Assert.AreEqual(1, createdAtActionResult.RouteValues["id"]);
    }

    [TestMethod]
    public async Task CreateCustomer_CallsServiceWithCorrectCustomer()
    {
        // Arrange
        var customer = new Customer
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane.smith@example.com"
        };

        Customer capturedCustomer = null;
        _mockCustomerService.Setup(s => s.CreateCustomer(It.IsAny<Customer>()))
            .Callback<Customer>(c => capturedCustomer = c)
            .Returns(Task.CompletedTask);

        // Act
        await _controller.CreateCustomer(customer);

        // Assert
        Assert.IsNotNull(capturedCustomer);
        Assert.AreEqual(customer.FirstName, capturedCustomer.FirstName);
        Assert.AreEqual(customer.LastName, capturedCustomer.LastName);
        Assert.AreEqual(customer.Email, capturedCustomer.Email);
    }

    #endregion

    #region UpdateCustomer Tests

    [TestMethod]
    public async Task UpdateCustomer_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var customerId = 1;
        var customer = new Customer { Id = customerId, FirstName = "John", LastName = "Doe" };

        _mockCustomerService.Setup(s => s.UpdateCustomer(customer, false))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateCustomer(customerId, customer);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public async Task UpdateCustomer_WithMismatchedId_ReturnsBadRequest()
    {
        // Arrange
        var customerId = 1;
        var customer = new Customer { Id = 2, FirstName = "John", LastName = "Doe" };

        // Act
        var result = await _controller.UpdateCustomer(customerId, customer);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task UpdateCustomer_WithNonExistentCustomer_ReturnsNotFound()
    {
        // Arrange
        var customerId = 999;
        var customer = new Customer { Id = customerId, FirstName = "John", LastName = "Doe" };

        _mockCustomerService.Setup(s => s.UpdateCustomer(customer, false))
            .ThrowsAsync(new Exception("Customer not found"));

        // Act
        var result = await _controller.UpdateCustomer(customerId, customer);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task UpdateCustomer_CallsServiceWithCorrectCustomer()
    {
        // Arrange
        var customerId = 5;
        var customer = new Customer
        {
            Id = customerId,
            FirstName = "Updated",
            LastName = "Customer",
            Email = "updated@example.com"
        };

        Customer capturedCustomer = null;
        _mockCustomerService.Setup(s => s.UpdateCustomer(It.IsAny<Customer>(), false))
            .Callback<Customer, bool>((c, _) => capturedCustomer = c)
            .Returns(Task.CompletedTask);

        // Act
        await _controller.UpdateCustomer(customerId, customer);

        // Assert
        Assert.IsNotNull(capturedCustomer);
        Assert.AreEqual(customer.Id, capturedCustomer.Id);
        Assert.AreEqual(customer.FirstName, capturedCustomer.FirstName);
        Assert.AreEqual(customer.LastName, capturedCustomer.LastName);
        Assert.AreEqual(customer.Email, capturedCustomer.Email);
    }

    #endregion
}*/
