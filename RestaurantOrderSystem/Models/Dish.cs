namespace RestaurantOrderSystem.Models
{
    public class Dish
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }

        //   Път до снимката
        public string ImagePath { get; set; }
        

        public override string ToString()
        {
            return $"{Name} | {Category} | {Price:F2} лв.";
        }
    }
}