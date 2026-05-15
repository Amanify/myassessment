namespace BankSprint1.Domain
{
    /// <summary>
    /// Investment account:
    ///   • variable interest rate (compounded on the full balance)
    ///   • fixed fee charged on a failed withdrawal (e.g. insufficient funds)
    ///   • no overdraft allowed
    /// </summary>
    public sealed class InvestmentAccount : Account
    {
        private decimal _interestRate;
        private readonly decimal _failedTransactionFee;

        public decimal InterestRate
        {
            get => _interestRate;
            set => _interestRate = value;       // "variable" – may be updated
        }

        public InvestmentAccount(
            string accountId,
            string accountName,
            decimal openingBalance,
            Person owner,
            decimal interestRate,
            decimal failedTransactionFee)
            : base(accountId, accountName, openingBalance, owner)
        {
            _interestRate          = interestRate;
            _failedTransactionFee  = failedTransactionFee;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0m)
            {
                SetStatus("Withdrawal Failed: amount must be greater than zero.");
                return;
            }

            if (amount > balance)
            {
                // No overdraft. Charge a failed-transaction fee, discounted for staff.
                decimal fee = _failedTransactionFee * owner.FeeMultiplier;
                balance -= fee;
                SetStatus($"Withdrawal Failed: Insufficient Funds. Fee charged: ${fee:F2}");
                return;
            }

            balance -= amount;
            SetStatus($"Withdrawal Successful: -${amount:F2}");
        }

        public override decimal CalculateInterest()
        {
            decimal interest = balance * _interestRate;
            balance += interest;
            SetStatus($"Interest Applied: +${interest:F2} (rate {(_interestRate * 100):F2}%)");
            return interest;
        }
    }
}
