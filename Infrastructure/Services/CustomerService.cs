using System;
using Dapper;
using Domain.Obshi;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private readonly DataContext context = new();
    public async Task<int> CreateCustomerAsync(Customers customer)
    {
        try
        {
            using var connection = context.GetDbConnection();
            var cmd = @"insert into customers (fullname)
                    values (@fullname)";
            var result = await connection.ExecuteAsync(cmd);
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Creat Nodurust, {ex.Message}");
        }
        return 0!;
    }

    public async Task<int> DeleteCustomerAsunc(int id)
    {
        using var connection = context.GetDbConnection();
        var cmd = @"delete from  customers
                    where id=@id ";
        var result = await connection.ExecuteAsync(cmd, new { id = id });

        return result;
    }

    public async Task<List<Customers>> GetAllCustomerAsync()
    {
        using var connection = context.GetDbConnection();
        var cmd = @"select * from customers";
        var result = await connection.QueryAsync<Customers>(cmd);

        return result.ToList();
    }

    public async Task<Customers?> GetCustomerByIdAsync(int id)
    {
        using var connection = context.GetDbConnection();
        var cmd = @"select * from customers
                    where id=@id";
        var result = await connection.QuerySingleOrDefaultAsync<Customers>(cmd);

        return result;
    }

    public async Task<int> UpdateCustomerAsunc(Customers customer)
    {
        using var connection = context.GetDbConnection();
        var cmd = @"update customers 
                    set 
                    fullname=@fullname
                    where id=@id";
        var result = await connection.ExecuteAsync(cmd, customer);

        return result;
    }
}
