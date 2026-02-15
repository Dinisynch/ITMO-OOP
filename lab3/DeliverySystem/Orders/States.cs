using DeliverySystem.Pricing;

namespace DeliverySystem.Orders
{
    public interface IOrderState
    {
        string Name { get; }
        void Next();
        void Cancel();
    }

    public class PreparingState : IOrderState
    {
        private readonly Order _order;
        public string Name => "Preparing";

        public PreparingState(Order order) => _order = order;

        public void Next()
            => _order.SetState(new DeliveringState(_order));

        public void Cancel()
        {
            _order.Refund(new FullRefundPolicy());
            _order.SetState(new CancelledState());
        }
    }

    public class DeliveringState : IOrderState
    {
        private readonly Order _order;
        public string Name => "Delivering";

        public DeliveringState(Order order) => _order = order;

        public void Next()
            => _order.SetState(new CompletedState());

        public void Cancel()
        {
            _order.Refund(new PartialRefundPolicy(0.3m));
            _order.SetState(new CancelledState());
        }
    }

    public class CompletedState : IOrderState
    {
        public string Name => "Completed";

        public void Next()
            => throw new InvalidOperationException("Order already completed.");

        public void Cancel()
            => throw new InvalidOperationException("Completed order cannot be cancelled.");
    }

    public class CancelledState : IOrderState
    {
        public string Name => "Cancelled";

        public void Next()
            => throw new InvalidOperationException("Cancelled order cannot change state.");

        public void Cancel()
            => throw new InvalidOperationException("Order already cancelled.");
    }

}