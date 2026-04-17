using System.Linq;
using RestaurantOrderSystem.Data;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.Services
{
    public class OrderService
    {
        public Order CreateOrder(int table)
        {
            var order = new Order
            {
                Id = AppData.Orders.Count + 1,
                TableNumber = table
            };

            AppData.Orders.Add(order);
            return order;
        }

        public void AddDish(int orderId, Dish dish)
        {
            var order = AppData.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null) return;

            var existing = order.Items.FirstOrDefault(i => i.Dish.Id == dish.Id);
            if (existing != null)
                existing.Quantity++;
            else
                order.Items.Add(new OrderItem { Dish = dish, Quantity = 1 });
        }
    }
}   