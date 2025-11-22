using Ordering.Core.Entities;

namespace Ordering.Core;

public interface ICustomerRepository
{
    List<Customer> FindByStatusAndMinSpending(CustomerStatus status, double minSpending);
}