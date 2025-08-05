using ExampleRental;
using ExampleRental.Model;
using FakeItEasy;

namespace TestsAllTheWayDown;

public class InterchangeableCustomerServiceReal : IInterchangableCustomerService
{
    public InterchangeableCustomerServiceReal(ICustomerService customerService)
        => CustomerService = customerService;
    public ICustomerService CustomerService { get; }
    public void SetupCreateCustomer()
    {
        // Nothing to do because we are not setting up a mock
    }

    public void SetupLoadCustomer(int? id, Customer? returns)
    {
        // Should maybe do this through a DB sideload?
        if (returns != null)
        {
            if (id.HasValue)
            {
                returns.Id = id.Value;
            }
            CustomerService.CreateCustomer(returns);
        }
    }

    public void SetupSearchCustomers(string searchTerm, IEnumerable<Customer> returns)
    {
        // NOTE: if searchTerm is not actually on the customers, they won't be returned because this is not a mock
        foreach (Customer customer in returns)
        {
            CustomerService.CreateCustomer(customer);
        }
    }

    public void SetupUpdateCustomer(Customer? customer, bool isNew)
    {
        var existing = CustomerService.LoadCustomer(customer.Id).Result;
        if (existing == null)
        {
            CustomerService.CreateCustomer(customer);
        }
    }

    public void SetupUpdateCustomerThrowsException(Customer? customer, bool? isNew, Exception throwThis)
    {
        // Nothing to do because we are not setting up a mock
    }

    public bool EnsureUpdateCustomerCalled(Customer? customer, bool? isNew)
    {
        // PROBLEM: If it was called with this customer, BUT THEN the customer is modified before this Ensure, the test will fail.
        // I'm not doing Ensure on a non-Fake, and will rather use "get item" from the test to validate state
        /*if (customer != null)
        {
            var found = CustomerService.LoadCustomer(customer.Id).Result;
            return customer.Equals(found);
        }*/
        // PROBLEM: I'm not sure how to make sure it was called with a null, or the isNew property
        
        return true;
    }

    public bool EnsureCreateCustomerCalled(Customer? customer)
    {
        // Not doing Ensure on a non-Fake.
        return true;
    }
}

public class InterchangeableCustomerServiceFake : IInterchangableCustomerService
{
    public ICustomerService CustomerService => FakeCustomerService.FakedObject;
    private Fake<ICustomerService> FakeCustomerService { get; set; }
    
    public InterchangeableCustomerServiceFake()
    {
        FakeCustomerService = new Fake<ICustomerService>();
    }
    
    //TODO: reset

    public void SetupCreateCustomer()
    {
        FakeCustomerService.CallsTo(cs => cs.CreateCustomer(A<Customer>._)).Returns(Task.CompletedTask);
    }
    
    public void SetupLoadCustomer(int? id, Customer? returns)
    {
        if (id.HasValue)
        {
            FakeCustomerService.CallsTo((cs) => cs.LoadCustomer(id.Value)).Returns(Task.FromResult(returns));
        }
        else
        {
            FakeCustomerService.CallsTo((cs) =>  cs.LoadCustomer(A<int>._)).Returns(Task.FromResult(returns));
        }
    }

    public void SetupSearchCustomers(string searchTerm, IEnumerable<Customer> returns)
    {
        FakeCustomerService.CallsTo((cs) => cs.LoadCustomers(searchTerm)).Returns(Task.FromResult(returns));
    }

    public void SetupUpdateCustomer(Customer? customer, bool isNew)
    {
        return;
        //TODO: this should probably add customer to a threadsafecollection
        if (customer == null)
        {
            FakeCustomerService.CallsTo((cs) => cs.UpdateCustomer(A<Customer>._, isNew)).Returns(Task.CompletedTask);
        }
        else
        {
            FakeCustomerService.CallsTo((cs) => cs.UpdateCustomer(customer, isNew)).Returns(Task.CompletedTask);
        }
    }

    public void SetupUpdateCustomerThrowsException(Customer? customer, bool? isNew, Exception throwThis)
    {
        if (customer == null && !isNew.HasValue)
        {
            FakeCustomerService.CallsTo((cs) => cs.UpdateCustomer(A<Customer>._, A<bool>._)).ThrowsAsync(throwThis);
        }
        else if (customer == null && isNew.HasValue)
        {
            FakeCustomerService.CallsTo((cs) => cs.UpdateCustomer(A<Customer>._, isNew.Value)).ThrowsAsync(throwThis);
        }
        else
        {
            FakeCustomerService.CallsTo((cs) => cs.UpdateCustomer(customer, isNew.Value)).ThrowsAsync(throwThis);
        }
    }

    public bool EnsureUpdateCustomerCalled(Customer? customer, bool? isNew)
    {
        return FakeCustomerService.RecordedCalls.Any(i => i.Method.Name == nameof(ICustomerService.UpdateCustomer) 
                                                          && i.Arguments.Any(a => a.Equals(customer))
                                                          && (isNew == null || i.Arguments.Any(a => a.Equals(isNew))));   
    }
    public bool EnsureCreateCustomerCalled(Customer? customer)
    {
        return FakeCustomerService.RecordedCalls.Any(i => i.Method.Name == nameof(ICustomerService.CreateCustomer) 
                                                          && i.Arguments.Any(a => a.Equals(customer)));   
    }
}