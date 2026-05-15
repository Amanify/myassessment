namespace BankSprint1.Domain
{
    /// <summary>
    /// Everyday account: no interest, no overdraft, no transaction fees.
    /// </summary>
    public sealed class EverydayAccount : Account
    {
        public EverydayAccount(string accountId, string accountName, decimal openingBalance, Person owner)
            : base(accountId, accountName, openingBalance, owner)
        {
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
                // No overdraft, no fee on failure.
                SetStatus("Withdrawal Failed: Insufficient Funds.");
                return;
            }
            balance -= amount;
            SetStatus($"Withdrawal Successful: -${amount:F2}");
        }

        // CalculateInterest() inherits the base "not applicable" implementation.
    }
}
