namespace Calculator.Services
{
    public class PricingService
    {
        public (decimal discount, decimal vat, decimal total) Calculate(decimal subtotal)
        {
            decimal discount = subtotal * 0.075m;
            decimal discountedAmount = subtotal - discount;
            decimal vat = discountedAmount * 0.15m;
            decimal total = discountedAmount + vat;

            return (
                Math.Round(discount, 2, MidpointRounding.ToEven),
                Math.Round(vat, 2, MidpointRounding.ToEven),
                Math.Round(total, 2, MidpointRounding.ToEven)
            );
        }
    }
}
