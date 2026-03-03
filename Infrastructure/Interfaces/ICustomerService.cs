using System;
using Domain.Obshi;

namespace Infrastructure.Interfaces;

public interface ICustomerService
{
    Task<int> CreateCustomerAsync(Customers customer);
    Task<List<Customers>> GetAllCustomerAsync();
    Task<Customers?>  GetCustomerByIdAsync(int id);
    Task<int> UpdateCustomerAsunc(Customers customer);
    Task<int> DeleteCustomerAsunc(int id);
}
