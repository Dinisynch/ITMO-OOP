namespace DeliverySystem.Pricing
{
    public interface IRefundPolicy
    {
        decimal CalculateRefund(decimal paidAmount);
    }

    public class FullRefundPolicy : IRefundPolicy
    {
        public decimal CalculateRefund(decimal paidAmount) => paidAmount;
    }

    public class PartialRefundPolicy : IRefundPolicy
    {
        private readonly decimal _penaltyRate;

        public PartialRefundPolicy(decimal penaltyRate)
        {
            _penaltyRate = penaltyRate;
        }

        public decimal CalculateRefund(decimal paidAmount)
            => paidAmount * (1 - _penaltyRate);
    }

}