using DeliverySystem.Menu;

namespace DeliverySystem.Pricing
{
    public interface IOrderStrategy
    {
        decimal CalculatePrice(IReadOnlyList<Dish> dishes);
        TimeSpan CalculateDeliveryTime();
    }

    public class StandardOrderStrategy : IOrderStrategy
    {
        public decimal CalculatePrice(IReadOnlyList<Dish> dishes)
            => dishes.Sum(d => d.Price);

        public TimeSpan CalculateDeliveryTime()
            => TimeSpan.FromMinutes(60);
    }

    public class FastDeliveryStrategy : IOrderStrategy
    {
        public decimal CalculatePrice(IReadOnlyList<Dish> dishes)
            => dishes.Sum(d => d.Price) * 1.2m;

        public TimeSpan CalculateDeliveryTime()
            => TimeSpan.FromMinutes(30);
    }

    public class PersonalPreferenceStrategy : IOrderStrategy
    {
        private const decimal Discount = 0.15m;

        public decimal CalculatePrice(IReadOnlyList<Dish> dishes)
            => dishes.Sum(d => d.Price) * (1 - Discount);

        public TimeSpan CalculateDeliveryTime()
            => TimeSpan.FromMinutes(45);
    }
}