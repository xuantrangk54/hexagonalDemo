using Ordering.Core;
using Ordering.Core.Entities;

namespace Ordering.Application.UseCases;

public class CustomerService {
    private  ICustomerRepository customerRepository;
    public CustomerService(ICustomerRepository customerRepository) {
        this.customerRepository = customerRepository;
    }
    public List<Customer> findActiveVipCustomers() {
        return customerRepository.FindByStatusAndMinSpending(CustomerStatus.ACTIVE, 10000000.0);
    }
}