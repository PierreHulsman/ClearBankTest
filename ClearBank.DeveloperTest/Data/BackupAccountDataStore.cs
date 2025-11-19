using ClearBank.DeveloperTest.Data.Interfaces;
using ClearBank.DeveloperTest.Types;
using System.Collections.Generic;

namespace ClearBank.DeveloperTest.Data
{
    public class BackupAccountDataStore : IAccountDataStore
    {
        //Adding in memory data for testing
        List<Account> accounts = new List<Account> {
            new Account {AccountNumber = "1", Status = AccountStatus.Live, AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments, Balance = 1000},
            new Account {AccountNumber = "2", Status = AccountStatus.Disabled, AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments, Balance = 1000},
            new Account {AccountNumber = "3", Status = AccountStatus.InboundPaymentsOnly, AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments, Balance = 1000},
            new Account {AccountNumber = "4", Status = AccountStatus.Live, AllowedPaymentSchemes = AllowedPaymentSchemes.Bacs, Balance = 1000},
            new Account {AccountNumber = "5", Status = AccountStatus.Disabled, AllowedPaymentSchemes = AllowedPaymentSchemes.Bacs, Balance = 1000},
            new Account {AccountNumber = "6", Status = AccountStatus.InboundPaymentsOnly, AllowedPaymentSchemes = AllowedPaymentSchemes.Bacs, Balance = 1000},
            new Account {AccountNumber = "7", Status = AccountStatus.Live, AllowedPaymentSchemes = AllowedPaymentSchemes.Chaps, Balance = 1000},
            new Account {AccountNumber = "8", Status = AccountStatus.Disabled, AllowedPaymentSchemes = AllowedPaymentSchemes.Chaps, Balance = 1000},
            new Account {AccountNumber = "9", Status = AccountStatus.InboundPaymentsOnly, AllowedPaymentSchemes = AllowedPaymentSchemes.Chaps, Balance = 1000}

        };

        public Account GetAccount(string accountNumber)
        {
            // Access backup data base to retrieve account, code removed for brevity 
            return accounts.Find(x => x.AccountNumber == accountNumber);
        }

        public void UpdateAccount(Account account)
        {
            // Update account in backup database, code removed for brevity
        }
    }
}
