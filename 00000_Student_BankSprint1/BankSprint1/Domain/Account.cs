using System;

namespace BankSprint1.Domain
{
    /// <summary>
    /// Abstract base account. Cannot be instantiated directly – callers must
    /// pick a concrete subtype (Everyday / Investment / Omni). Centralises the
    /// shared state (id, name, balance, last transaction status) and the
    /// default Deposit behaviour, which is identical across every product.
    /// </summary>
    public abstract class Account
    {
        // --- Private state (Encapsulation) ------------------------------------
        private readonly string _accountId;
        private readonly string _accountName;
        private string _lastTransactionStatus = "No transactions yet";

        // --- Protected state, shared with subclasses --------------------------
        protected decimal balance;
        protected readonly Person owner;

        // --- Public read-only properties --------------------------------------
        public string AccountId => _accountId;
        public string AccountName => _accountName;
        public decimal Balance => balance;
        public string LastTransactionStatus => _lastTransactionStatus;
        public Person Owner => owner;

        // --- Constructor chaining --------------------------------------------
        protected Account(string accountId, string accountName, decimal openingBalance, Person owner)
        {
            if (string.IsNullOrWhiteSpace(accountId))
                throw new ArgumentException("Account ID is required.", nameof(accountId));
            if (string.IsNullOrWhiteSpace(accountName))
                throw new ArgumentException("Account name is required.", nameof(accountName));

            _accountId   = accountId;
            _accountName = accountName;
            balance      = openingBalance;
            this.owner   = owner ?? throw new ArgumentNullException(nameof(owner));
        }

        // --- Status helper ----------------------------------------------------
        protected void SetStatus(string status) => _lastTransactionStatus = status;

        // --- Default deposit behaviour ---------------------------------------
        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0m)
            {
                SetStatus("Deposit Failed: amount must be greater than zero.");
                return;
            }
            balance += amount;
            SetStatus($"Deposit Successful: +${amount:F2}");
        }

        /// <summary>
        /// Each subtype defines its own withdrawal rules (overdraft, fees…).
        /// </summary>
        public abstract void Withdraw(decimal amount);

        /// <summary>
        /// Each subtype defines its own interest rule. Default = none.
        /// </summary>
        public virtual decimal CalculateInterest()
        {
            SetStatus("No interest applicable on this account type.");
            return 0m;
        }

        public override string ToString()
            => $"[{AccountId}] {AccountName} | Balance: ${Balance:F2} | {LastTransactionStatus}";
    }
}
