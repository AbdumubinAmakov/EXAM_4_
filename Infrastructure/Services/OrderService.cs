using System;
using Dapper;
using Domain.Obshi;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class OrderService : IOrdersService
{
    private readonly DataContext context = new();
    public async Task<int> CreateOrderAsync(Orders Order)
    {
        try
        {
            using var connection = context.GetDbConnection();
            var cmd = @"insert into Orders (customerid,amount,createdat)
                    values (@customerid,@amount,@createdat)";
            var result = await connection.ExecuteAsync(cmd);
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Creat Nodurust, {ex.Message}");
        }
        return 0!;
    }
    public async Task<int> DeleteOrderAsunc(int id)
    {
        try
        {
            using var connection = context.GetDbConnection();
            var cmd = @"delete from  Orders
                    where id=@id ";
            var result = await connection.ExecuteAsync(cmd, new { id = id });

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Delet khatogi dorad{ex.Message}"); ;
        }
        return 0!;

    }
    public async Task<List<Orders>> GetAllOrderAsync()
    {
        using var connection = context.GetDbConnection();
        var cmd = @"select * from Orders";
        var result = await connection.QueryAsync<Orders>(cmd);

        return result.ToList();
    }
    public async Task<Orders?> GetOrderByIdAsync(int id)
    {
        using var connection = context.GetDbConnection();
        var cmd = @"select * from Orders
                    where id=@id";
        var result = await connection.QuerySingleOrDefaultAsync<Orders>(cmd);

        return result;
    }
    public async Task<int> UpdateOrderAsunc(Orders Order)
    {
        using var connection = context.GetDbConnection();
        var cmd = @"update Orders 
                    set 
                    fullname=@fullname
                    where id=@id";
        var result = await connection.ExecuteAsync(cmd, Order);

        return result;
    }
    public async Task<List<OrdderDTO>> GetAllOrderDTOAsync()
    {
        using var connection = context.GetDbConnection();
        var cmd = @"select o.id, c.fullname, o.amount, o.createdat 
                    from Orders o
                    join customers c on c.id=o.customerid";
        var result = await connection.QueryAsync<OrdderDTO>(cmd);

        return result.ToList();
    }

    public async Task<decimal> GetAllSumOrderAsync()
    {
        using var connection = context.GetDbConnection();
        var cmd = @"select sum(amount)
                    from Orders";
        var result = await connection.ExecuteScalarAsync<decimal>(cmd);

        return result;
    }

    public async Task<List<COrderDTO>> GetAllCountOrderAsync()
    {
        using var connection = context.GetDbConnection();
        var cmd = @"select c.fullname, count(o.id) as orderCount
                    from Orders o
                    join customers c on c.id=o.customerid
                    group by c.id, c.fullname";
        var result = await connection.QueryAsync<COrderDTO>(cmd);

        return result.ToList();
    }

    public async Task<List<Sum>> GetAllSumCustomerOrderAsync()
    {
        using var connection = context.GetDbConnection();
        var cmd = @"select c.fullname, sum(o.amount) as ordersum
                    from Orders o
                    join customers c on c.id=o.customerid
                    group by c.id, c.fullname
                    order by sum(o.amount) desc
                    limit 3";
        var result = await connection.QueryAsync<Sum>(cmd);

        return result.ToList();
    }
}
