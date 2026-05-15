namespace BankSprint1.Domain
{
    /// <summary>
    /// Omni account:
    ///   • Pays interest only on the portion of the balance above $1,000.
    ///   • Allows a configurable overdraft.
    ///   • Charges a fixed fee on failed transactions (overdraft limit exceeded).
    /// </summary>
    public sealed class OmniAccount : Account
    {
        private const decimal InterestThreshold = 1000m;

        private readonly decimal _interestRate;
        private readonly decimal _failedTransactionFee;
        private readonly decimal _overdraftLimit;

        public decimal OverdraftLimit => _overdraftLimit;

        public OmniAccount(
            string accountId,
            string accountName,
            decimal openingBalance,
            Person owner,
            decimal interestRate,
            decimal failedTransactionFee,
            decimal overdraftLimit)
            : base(accountId, accountName, openingBalance, owner)
        {
            _interestRate          = interestRate;
            _failedTransactionFee  = failedTransactionFee;
            _overdraftLimit        = overdraftLimit;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0m)
            {
                SetStatus("Withdrawal Failed: amount must be greater than zero.");
                return;
            }

            // Allow overdraft, but not beyond the limit.
            if (balance - amount < -_overdraftLimit)
            {
                decimal fee = _failedTransactionFee * owner.FeeMultiplier;
                balance -= fee;
                SetStatus($"Withdrawal Failed: Overdraft limit (${_overdraftLimit:F2}) exceeded. Fee charged: ${fee:F2}");
                return;
            }

            balance -= amount;
            string note = balance < 0m ? " (using overdraft)" : string.Empty;
            SetStatus($"Withdrawal Successful: -${amount:F2}{note}");
        }

        public override decimal CalculateInterest()
        {
            if (balance <= InterestThreshold)
            {
                SetStatus($"No interest: balance must exceed ${InterestThreshold:F2}.");
                return 0m;
            }

            decimal eligible = balance - InterestThreshold;
            decimal interest = eligible * _interestRate;
            balance += interest;
            SetStatus($"Interest Applied: +${interest:F2} (on ${eligible:F2} @ {(_interestRate * 100):F2}%)");
            return interest;
        }
    }
}
