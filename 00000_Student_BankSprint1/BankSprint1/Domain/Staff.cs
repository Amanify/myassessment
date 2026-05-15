using System.Collections.Generic;

namespace BankSprint1.Domain
{
    /// <summary>
    /// Bank staff member. Receives a 50% discount on any transaction fees.
    /// Also owns a personal set of accounts so staff can be demoed in the GUI.
    /// </summary>
    public class Staff : Person
    {
        private readonly List<Account> _accounts = new();
        public IReadOnlyList<Account> Accounts => _accounts;

        public override decimal FeeMultiplier => 0.5m;   // 50% staff discount
        public override string Role => "Staff";

        public Staff(string customerNumber, string name, string contactDetails)
            : base(customerNumber, name, contactDetails)
        {
            _accounts.Add(new EverydayAccount(
                $"EVR-{customerNumber}", "Everyday", 0m, this));

            _accounts.Add(new InvestmentAccount(
                $"INV-{customerNumber}", "Investment", 0m, this,
                interestRate: 0.035m,
                failedTransactionFee: 10m));

            _accounts.Add(new OmniAccount(
                $"OMN-{customerNumber}", "Omni", 0m, this,
                interestRate: 0.02m,
                failedTransactionFee: 10m,
                overdraftLimit: 500m));
        }
    }
}
