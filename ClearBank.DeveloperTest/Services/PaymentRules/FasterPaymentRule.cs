using ClearBank.DeveloperTest.Services.Interfaces;
using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Services.PaymentRules
{
    public class FasterPaymentRule : IPaymentRule
    {
        //Checks if the payment is valid
        public bool CanProcess(Account account, MakePaymentRequest request)
        {
            return account != null &&
                account.AllowedPaymentSchemes.HasFlag(AllowedPaymentSchemes.FasterPayments) &&
                account.Balance >= request.Amount;
        }
    }
}
