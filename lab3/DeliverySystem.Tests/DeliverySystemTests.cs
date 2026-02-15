using Xunit;
using DeliverySystem.Menu;
using DeliverySystem.Orders;
using DeliverySystem.Pricing;

namespace DeliverySystem.Tests
{
    public class TestObserver : IOrderObserver
    {
        public string? LastState { get; private set; }
        public decimal? LastRefund { get; private set; }

        public void OnStateChanged(string newState) => LastState = newState;
        public void OnOrderCancelled(decimal refundAmount) => LastRefund = refundAmount;
    }

    public class DeliverySystemTests
    {
        [Fact]
        public void StandardMenuFactory_CreatesExpectedDishes()
        {
            var factory = new StandardMenuFactory();
            var menu = factory.CreateMenu();

            Assert.Contains(menu.Dishes, d => d.Name == "Pizza" && d.Price == 10m);
            Assert.Contains(menu.Dishes, d => d.Name == "Burger" && d.Price == 8m);
        }

        [Fact]
        public void PremiumMenuFactory_CreatesExpectedDishes()
        {
            var factory = new PremiumMenuFactory();
            var menu = factory.CreateMenu();

            Assert.Contains(menu.Dishes, d => d.Name == "Steak" && d.Price == 25m);
            Assert.Contains(menu.Dishes, d => d.Name == "Salmon" && d.Price == 22m);
        }

        [Fact]
        public void FoodMenu_GetDish_ThrowsWhenMissing()
        {
            var menu = new FoodMenu();
            menu.AddDish(new Dish("Sushi", 12m));

            Assert.Throws<KeyNotFoundException>(() => menu.GetDish("NonExistent"));
        }

        [Fact]
        public void PricingStrategies_CalculatePriceAndTime()
        {
            var dishes = new List<Dish>
            {
                new Dish("A", 5m),
                new Dish("B", 15m)
            };

            var std = new StandardOrderStrategy();
            Assert.Equal(20m, std.CalculatePrice(dishes));
            Assert.Equal(TimeSpan.FromMinutes(60), std.CalculateDeliveryTime());

            var fast = new FastDeliveryStrategy();
            Assert.Equal(20m * 1.2m, fast.CalculatePrice(dishes));
            Assert.Equal(TimeSpan.FromMinutes(30), fast.CalculateDeliveryTime());

            var personal = new PersonalPreferenceStrategy();
            Assert.Equal(20m * (1 - 0.15m), personal.CalculatePrice(dishes));
            Assert.Equal(TimeSpan.FromMinutes(45), personal.CalculateDeliveryTime());
        }

        [Fact]
        public void OrderBuilder_BuildValidation()
        {
            var builder = new OrderBuilder();
            Assert.Throws<InvalidOperationException>(() => builder.AddDish("Pizza"));

            Assert.Throws<InvalidOperationException>(() => builder.Build());

            var menu = new FoodMenu();
            menu.AddDish(new Dish("Pizza", 10m));
            builder.Reset().FromMenu(menu).AddDish("Pizza");
            Assert.Throws<InvalidOperationException>(() => builder.Build());

            builder.Reset().WithStrategy(new StandardOrderStrategy());
            Assert.Throws<InvalidOperationException>(() => builder.Build());
        }

        [Fact]
        public void OrderDirector_ConstructsOrderAndCalculatesTotal()
        {
            var menu = new FoodMenu();
            menu.AddDish(new Dish("Pizza", 10m));
            menu.AddDish(new Dish("Burger", 8m));

            var builder = new OrderBuilder();
            var director = new OrderDirector();

            var order = director.ConstructStandard(builder, menu, new[] { "Pizza", "Burger" }.ToList());
            Assert.Equal("Preparing", order.State);
            Assert.Equal(18m, order.TotalPrice);

            var orderFast = director.ConstructFast(builder, menu, new[] { "Pizza" }.ToList());
            Assert.Equal(12m, orderFast.TotalPrice);
        }

        [Fact]
        public void Order_StateTransitions_And_CompletedExceptions()
        {
            var menu = new FoodMenu();
            menu.AddDish(new Dish("Pizza", 10m));
            var builder = new OrderBuilder();
            var order = builder
                .Reset()
                .FromMenu(menu)
                .WithStrategy(new StandardOrderStrategy())
                .AddDish("Pizza")
                .Build();

            Assert.Equal("Preparing", order.State);

            order.NextState();
            Assert.Equal("Delivering", order.State);

            order.NextState();
            Assert.Equal("Completed", order.State);

            Assert.Throws<InvalidOperationException>(() => order.NextState());

            Assert.Throws<InvalidOperationException>(() => order.Cancel());
        }

        [Fact]
        public void Order_Cancel_Preparing_FullRefund_And_ObserverNotified()
        {
            var menu = new FoodMenu();
            menu.AddDish(new Dish("Pizza", 10m));
            var builder = new OrderBuilder();
            var order = builder
                .Reset()
                .FromMenu(menu)
                .WithStrategy(new StandardOrderStrategy())
                .AddDish("Pizza")
                .Build();

            var observer = new TestObserver();
            order.Attach(observer);

            order.Cancel();

            Assert.Equal("Cancelled", order.State);
            Assert.Equal(10m, order.RefundedAmount);
            Assert.Equal(10m, observer.LastRefund);
            Assert.Equal("Cancelled", observer.LastState);
        }

        [Fact]
        public void Order_Cancel_Delivering_PartialRefund_And_ObserverNotified()
        {
            var menu = new FoodMenu();
            menu.AddDish(new Dish("Pizza", 10m));
            var builder = new OrderBuilder();
            var order = builder
                .Reset()
                .FromMenu(menu)
                .WithStrategy(new StandardOrderStrategy())
                .AddDish("Pizza")
                .Build();

            var observer = new TestObserver();
            order.Attach(observer);

            order.NextState();
            Assert.Equal("Delivering", order.State);

            order.Cancel();

            Assert.Equal("Cancelled", order.State);
            Assert.Equal(10m * (1 - 0.3m), order.RefundedAmount);
            Assert.Equal(order.RefundedAmount, observer.LastRefund);
            Assert.Equal("Cancelled", observer.LastState);
        }

        [Fact]
        public void RefundMethod_CanBeCalledDirectly_WithArbitraryPolicy()
        {
            var menu = new FoodMenu();
            menu.AddDish(new Dish("Pizza", 10m));

            var order = new Order(menu, new List<Dish> { menu.GetDish("Pizza") }, new StandardOrderStrategy());
            order.Refund(new PartialRefundPolicy(0.5m));
            Assert.Equal(5m, order.RefundedAmount);
        }
    }
}
