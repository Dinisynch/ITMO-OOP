namespace DeliverySystem.Menu
{
    public interface IMenuFactory
    {
        FoodMenu CreateMenu();
    }

    public class StandardMenuFactory : IMenuFactory
    {
        public FoodMenu CreateMenu()
        {
            var menu = new FoodMenu();
            menu.AddDish(new Dish("Pizza", 10));
            menu.AddDish(new Dish("Burger", 8));
            return menu;
        }
    }

    public class PremiumMenuFactory : IMenuFactory
    {
        public FoodMenu CreateMenu()
        {
            var menu = new FoodMenu();
            menu.AddDish(new Dish("Steak", 25));
            menu.AddDish(new Dish("Salmon", 22));
            return menu;
        }
    }
}