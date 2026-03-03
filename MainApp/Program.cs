using Domain.Obshi;
using Infrastructure.Services;

var order=new OrderService();

// var orderDTO=await order.GetAllOrderDTOAsync();
// foreach (var item in orderDTO)
// {
//     Console.WriteLine($"{item.id}, {item.fullname}, {item.amount}, {item.createdat}");
// }

// var sumorder=await order.GetAllSumOrderAsync();
// Console.WriteLine(sumorder);

// var CorderDTO=await order.GetAllCountOrderAsync();
// foreach (var item in CorderDTO)
// {
//     Console.WriteLine($"{item.fullname}, {item.orderCount}");
// }

// var CorderDTO=await order.GetAllSumCustomerOrderAsync();
// foreach (var item in CorderDTO)
// {
//     Console.WriteLine($"{item.fullname}, {item.ordersum}");
// }

var customers=new CustomerService();
var c=new Customers();
c.fullname="Hamid";
await customers.CreateCustomerAsync(c);

var cc=new Customers();
cc.id=1;
cc.fullname="Hamidd";
await customers.UpdateCustomerAsunc(cc);

await customers.DeleteCustomerAsunc(1);


await customers.GetAllCustomerAsync();


await customers.GetCustomerByIdAsync(1);