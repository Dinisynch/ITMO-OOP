namespace DeliverySystem.Menu;

public class FoodMenu
{
    private readonly List<Dish> _dishes = new();

    public IReadOnlyList<Dish> Dishes => _dishes;

    public void AddDish(Dish dish)
    {
        _dishes.Add(dish);
    }

    public Dish GetDish(string name)
    {
        foreach (var dish in _dishes)
        {
            if (dish.Name == name)
            {
                return dish;
            }
        }

        throw new KeyNotFoundException($"Dish '{name}' not found in menu");
    }

    public bool Contains(Dish dish)
    {
        if (dish == null)
        {
            return false;
        }
        foreach (var item in _dishes)
        {
            if (item.Name == dish.Name)
            {
                return true;
            }
        }
        return false;
    }
}