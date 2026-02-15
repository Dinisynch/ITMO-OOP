using DeliverySystem.Menu;
using DeliverySystem.Pricing;


namespace DeliverySystem.Orders
{
    public interface IOrderBuilder
    {
        IOrderBuilder Reset();

        IOrderBuilder FromMenu(FoodMenu menu);

        IOrderBuilder AddDish(string name);

        IOrderBuilder WithStrategy(IOrderStrategy strategy);

        IOrderBuilder AttachObserver(IOrderObserver observer);

        Order Build();
    }

    public class OrderBuilder : IOrderBuilder
    {
        private FoodMenu? _menu;
        private readonly List<Dish> _dishes = new();
        private IOrderStrategy? _strategy;
        private readonly List<IOrderObserver> _observers = new();

        public IOrderBuilder Reset()
        {
            _menu = null;
            _dishes.Clear();
            _strategy = null;
            _observers.Clear();
            return this;
        }

        public IOrderBuilder FromMenu(FoodMenu menu)
        {
            _menu = menu;
            return this;
        }

        public IOrderBuilder AddDish(string name)
        {
            if (_menu == null)
                throw new InvalidOperationException("Menu not set");

            var dish = _menu.GetDish(name);
            _dishes.Add(dish);
            return this;
        }

        public IOrderBuilder WithStrategy(IOrderStrategy strategy)
        {
            _strategy = strategy;
            return this;
        }

        public IOrderBuilder AttachObserver(IOrderObserver observer)
        {
            _observers.Add(observer);
            return this;
        }

        public Order Build()
        {
            if (_menu == null)
                throw new InvalidOperationException("Menu missing");

            if (_strategy == null)
                throw new InvalidOperationException("Strategy missing");

            var order = new Order(_menu, _dishes, _strategy);

            foreach (var obs in _observers)
                order.Attach(obs);

            return order;
        }
    }

    public class OrderDirector
    {
        public Order ConstructStandard(
            IOrderBuilder builder,
            FoodMenu menu,
            List<string> dishes)
        {
            builder.Reset()
                .FromMenu(menu)
                .WithStrategy(new StandardOrderStrategy());

            foreach (var d in dishes)
                builder.AddDish(d);

            return builder.Build();
        }

        public Order ConstructFast(
            IOrderBuilder builder,
            FoodMenu menu,
            List<string> dishes)
        {
            builder.Reset()
                .FromMenu(menu)
                .WithStrategy(new FastDeliveryStrategy());

            foreach (var d in dishes)
                builder.AddDish(d);

            return builder.Build();
        }

        public Order ConstructPersonal(
            IOrderBuilder builder,
            FoodMenu menu,
            List<string> dishes)
        {
            builder.Reset()
                .FromMenu(menu)
                .WithStrategy(new PersonalPreferenceStrategy());

            foreach (var d in dishes)
                builder.AddDish(d);

            return builder.Build();
        }
    }
}