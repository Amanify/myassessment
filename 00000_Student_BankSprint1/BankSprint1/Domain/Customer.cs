using System.Collections.Generic;

namespace BankSprint1.Domain
{
    /// <summary>
    /// Regular customer. Composes a collection of Accounts (one of each type
    /// for Sprint 1).
    /// </summary>
    public class Customer : Person
    {
        // Composition: Customer owns its Accounts.
        private readonly List<Account> _accounts = new();

        public IReadOnlyList<Account> Accounts => _accounts;

        public override decimal FeeMultiplier => 1.0m;
        public override string Role => "Customer";

        public Customer(string customerNumber, string name, string contactDetails)
            : base(customerNumber, name, contactDetails)
        {
            // Pre-populate one of each account type, as required for Sprint 1.
            _accounts.Add(new EverydayAccount(
                accountId:   $"EVR-{customerNumber}",
                accountName: "Everyday",
                openingBalance: 0m,
                owner: this));

            _accounts.Add(new InvestmentAccount(
                accountId:   $"INV-{customerNumber}",
                accountName: "Investment",
                openingBalance: 0m,
                owner: this,
                interestRate: 0.035m,        // 3.5% – variable
                failedTransactionFee: 10m));

            _accounts.Add(new OmniAccount(
                accountId:   $"OMN-{customerNumber}",
                accountName: "Omni",
                openingBalance: 0m,
                owner: this,
                interestRate: 0.02m,         // 2% on balance over $1,000
                failedTransactionFee: 10m,
                overdraftLimit: 500m));
        }
    }
}
