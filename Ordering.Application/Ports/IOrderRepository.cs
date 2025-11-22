
using Ordering.Core.Entities;
using System;
using System.Threading.Tasks;

namespace Ordering.Application.Ports
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<Order> GetByIdAsync(Guid id);
    }
}