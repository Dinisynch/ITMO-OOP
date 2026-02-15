namespace DeliverySystem
{
    public interface IOrderObserver
    {
        void OnStateChanged(string newState);
        void OnOrderCancelled(decimal refundAmount);
    }
    
    public class OrderLogger : IOrderObserver
    {
        public void OnStateChanged(string newState)
            => Console.WriteLine($"STATE: {newState}");

        public void OnOrderCancelled(decimal refundAmount)
            => Console.WriteLine($"CANCELLED, refund = {refundAmount}");
    }

}