using Ordering.Core;
using Ordering.Core.Entities;

namespace Ordering.Infrastructure;

public class MySqlCustomerRepository : ICustomerRepository
{
    public List<Customer> FindByStatusAndMinSpending(CustomerStatus status, double minSpending)
    {
        int statusValue = (status == CustomerStatus.ACTIVE) ? 1 : 0;
        return new List<Customer>(); // Giả lập kết quả trả về
    }
}