using System.Linq;
using RestaurantOrderSystem.Data;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.Services
{
    public class MenuService
    {
        public void AddDish(Dish dish)
        {
            dish.Id = AppData.Dishes.Count > 0 ? AppData.Dishes.Max(d => d.Id) + 1 : 1;
            AppData.Dishes.Add(dish);
        }

        public void DeleteDish(int id)
        {
            var d = AppData.Dishes.FirstOrDefault(x => x.Id == id);
            if (d != null) AppData.Dishes.Remove(d);
        }
    }
}