using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantOrderSystem.Models
{
    public class OrderItem
    {
        public Dish Dish { get; set; }
        public int Quantity { get; set; }
        public decimal Total => Dish.Price * Quantity;
    }
}
