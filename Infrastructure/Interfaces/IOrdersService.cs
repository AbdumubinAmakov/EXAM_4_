using System;
using Domain.Obshi;

namespace Infrastructure.Interfaces;

public interface IOrdersService
{
    Task<int> CreateOrderAsync(Orders Order);
    Task<List<Orders>> GetAllOrderAsync();
    Task<Orders?>  GetOrderByIdAsync(int id);
    Task<int> UpdateOrderAsunc(Orders Order);
    Task<int> DeleteOrderAsunc(int id);
    Task<List<OrdderDTO>> GetAllOrderDTOAsync();
    Task<decimal> GetAllSumOrderAsync();
    Task<List<Sum>> GetAllSumCustomerOrderAsync();
    Task<List<COrderDTO>> GetAllCountOrderAsync();
}
