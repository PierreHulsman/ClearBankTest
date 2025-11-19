using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Types;
using System.Configuration;
using ClearBank.DeveloperTest.Services.Interfaces;
using System.Collections.Generic;
using ClearBank.DeveloperTest.Data.Interfaces;
using ClearBank.DeveloperTest.Services.PaymentRules;
using System;

namespace ClearBank.DeveloperTest.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IDictionary<PaymentScheme, IPaymentRule> _paymentRules;
        private readonly IAccountDataStore _accountDataStore;

        public PaymentService(IAccountDataStore accountDataStore, IDictionary<PaymentScheme, IPaymentRule> paymentRules)
        {
            var dataStoreType = ConfigurationManager.AppSettings["DataStoreType"];
            _accountDataStore = new AccountDataStoreFactory(dataStoreType).Create();
            _paymentRules = new Dictionary<PaymentScheme, IPaymentRule> {
                { PaymentScheme.Bacs, new BacsPaymentRule()},
                { PaymentScheme.Chaps, new ChapsPaymentRule()},
                { PaymentScheme.FasterPayments, new FasterPaymentRule()}
            };
        }

        /// <summary>
        /// Processes a payment.
        /// </summary>
        /// <param name="request">The request containing the detials of the payment being made</param>
        /// <returns>The result object containing the details of the status of the payment.</returns>
        public MakePaymentResult MakePayment(MakePaymentRequest request)
        {
            var account = _accountDataStore.GetAccount(request.DebtorAccountNumber);

            var result = new MakePaymentResult();
            try
            {

                if (_paymentRules.TryGetValue(request.PaymentScheme, out var rule) && rule.CanProcess(account, request))
                {
                    account.Balance -= request.Amount;
                    _accountDataStore.UpdateAccount(account);
                    result.Account = account;
                    result.Success = true;
                    //Log info about success
                }
                else
                {
                    result.Success = false;
                    //Log info about failure
                }
                return result;
            }
            catch(Exception ex)
            {
                //Log error info 
                result.Success = false;
                return result;
            }
        }
    }
}
