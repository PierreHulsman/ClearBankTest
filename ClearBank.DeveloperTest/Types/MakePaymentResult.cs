namespace ClearBank.DeveloperTest.Types
{
    public class MakePaymentResult
    {
        public bool Success { get; set; }

        //Added account data to allow for confirmation of payment result.
        public Account Account { get; set; }
    }
}
