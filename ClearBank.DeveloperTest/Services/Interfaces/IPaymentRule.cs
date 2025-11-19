using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Services.Interfaces
{
    public interface IPaymentRule
    {
        public bool CanProcess(Account account, MakePaymentRequest request);
    }
}
