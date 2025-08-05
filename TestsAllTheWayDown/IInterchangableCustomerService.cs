using ExampleRental;
using ExampleRental.Model;

namespace TestsAllTheWayDown;

public interface IInterchangableCustomerService
{
    ICustomerService CustomerService { get; }
    void SetupCreateCustomer();
    void SetupLoadCustomer(int? id, Customer? returns);
    void SetupSearchCustomers(string searchTerm, IEnumerable<Customer> returns);
    void SetupUpdateCustomer(Customer? customer, bool isNew);
    void SetupUpdateCustomerThrowsException(Customer? customer, bool? isNew, Exception throwThis);
    bool EnsureUpdateCustomerCalled(Customer? customer, bool? isNew);
    bool EnsureCreateCustomerCalled(Customer? customer);
}