namespace DeliverySystem.Menu
{
    public class Dish
    {
        public string Name { get; }
        public decimal Price { get; }

        public Dish(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }
}