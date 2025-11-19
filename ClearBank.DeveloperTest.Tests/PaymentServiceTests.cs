using Xunit;
using Moq;
using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Types;
using ClearBank.DeveloperTest.Data.Interfaces;
using System.Collections.Generic;
using ClearBank.DeveloperTest.Services.Interfaces;

namespace ClearBank.DeveloperTest.Tests
{
    public class PaymentServiceTests
    {
        private readonly Mock<IAccountDataStore> _accountDataStoreMock;
        private readonly PaymentService _paymentService;

        public PaymentServiceTests()
        {
            _accountDataStoreMock = new Mock<IAccountDataStore>();
            var rules = new Dictionary<PaymentScheme, IPaymentRule>();
            _paymentService = new PaymentService(_accountDataStoreMock.Object, rules);
        }

        [Fact]
        public void MakePayment_ShouldFail_WhenAccountNotFound()
        {
            // Arrange
            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "123",
                Amount = 100,
                PaymentScheme = PaymentScheme.Bacs
            };

            // Act
            var result = _paymentService.MakePayment(request);

            // Assert
            Assert.False(result.Success);
        }

        [Fact]
        public void MakePayment_ShouldFail_WhenRuleCannotProcess_DueToAmount()
        {
            // Arrange

            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "1",
                Amount = 10000,
                PaymentScheme = PaymentScheme.Bacs
            };

            // Act
            var result = _paymentService.MakePayment(request);

            // Assert
            Assert.False(result.Success);
        }

        [Fact]
        public void MakePayment_ShouldFail_WhenRuleCannotProcess_DueToTypeMismatch()
        {
            // Arrange

            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "1",
                Amount = 1000, 
                PaymentScheme = PaymentScheme.Bacs
            };

            // Act
            var result = _paymentService.MakePayment(request);

            // Assert
            Assert.False(result.Success);
        }

        [Fact]
        public void MakePayment_ShouldFail_WhenRuleCannotProcess_DueToTypeStatus()
        {
            // Arrange

            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "8",
                Amount = 1000,
                PaymentScheme = PaymentScheme.Bacs
            };

            // Act
            var result = _paymentService.MakePayment(request);

            // Assert
            Assert.False(result.Success);
        }

        [Fact]
        public void MakeBacsPayment_ShouldSucceed_WhenRuleAllowsProcessing()
        {
            // Arrange
            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "4",
                Amount = 200,
                PaymentScheme = PaymentScheme.Bacs
            };

            // Act
            var result = _paymentService.MakePayment(request);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(800, result.Account.Balance);
        }

        [Fact]
        public void MakeChapsPayment_ShouldSucceed_WhenRuleAllowsProcessing()
        {
            // Arrange
            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "7",
                Amount = 200,
                PaymentScheme = PaymentScheme.Chaps
            };

            // Act
            var result = _paymentService.MakePayment(request);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(800, result.Account.Balance);
        }

        [Fact]
        public void MakeFasterPaymentsPayment_ShouldSucceed_WhenRuleAllowsProcessing()
        {
            // Arrange
            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "1",
                Amount = 200,
                PaymentScheme = PaymentScheme.FasterPayments
            };

            // Act
            var result = _paymentService.MakePayment(request);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(800, result.Account.Balance);
        }
    }
}
