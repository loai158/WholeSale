using Wholesale.Domain.Exception;

namespace Wholesale.Domain.Entities.ValueObjects
{
    public class Money
    {
        public const string DefaultCurrency = "EGP";

        public decimal Amount { get; }
        public string Currency { get; }

        public Money(decimal amount, string currency = DefaultCurrency)
        {
            if (amount < 0)
                throw new DomainException("المبلغ لا يمكن أن يكون سالبًا");
            if (string.IsNullOrWhiteSpace(currency))
                throw new DomainException("العملة مطلوبة");

            Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
            Currency = currency.ToUpperInvariant();
        }

        public static Money Zero => new(0);

        public static Money operator +(Money left, Money right)
        {
            if (left.Currency != right.Currency)
                throw new DomainException("لا يمكن الجمع بين عملتين مختلفتين");

            return new Money(left.Amount + right.Amount, left.Currency);
        }

        public static Money operator *(Money money, int quantity) =>
            new(money.Amount * quantity, money.Currency);
    }
}
