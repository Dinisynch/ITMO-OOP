using DeliverySystem.Menu;
using DeliverySystem.Pricing;

namespace DeliverySystem.Orders
{
    public class Order
    {
        private IOrderState _state;
        private readonly List<IOrderObserver> _observers = new();
        
        public FoodMenu Menu { get; }

        public IReadOnlyList<Dish> Dishes { get; }
        public IOrderStrategy Strategy { get; }
        public DateTime CreatedAt { get; }
        public decimal RefundedAmount { get; private set; }

        public string State => _state.Name;

        public decimal TotalPrice => Strategy.CalculatePrice(Dishes);

        public Order(FoodMenu menu, IReadOnlyList<Dish> dishes, IOrderStrategy strategy)
        {
            Menu = menu;
            Strategy = strategy;
            CreatedAt = DateTime.UtcNow;
            Dishes = new List<Dish>(dishes);
            _state = new PreparingState(this);
        }

        public void Attach(IOrderObserver observer) => _observers.Add(observer);

        public void SetState(IOrderState state)
        {
            _state = state;
            NotifyState();
        }

        public void NextState() => _state.Next();

        public void Cancel()
        {
            _state.Cancel();
            NotifyCancel();
        }

        public void Refund(IRefundPolicy policy)
        {
            RefundedAmount = policy.CalculateRefund(TotalPrice);
        }

        private void NotifyState()
        {
            foreach (var o in _observers)
                o.OnStateChanged(State);
        }

        private void NotifyCancel()
        {
            foreach (var o in _observers)
                o.OnOrderCancelled(RefundedAmount);
        }
    }

}