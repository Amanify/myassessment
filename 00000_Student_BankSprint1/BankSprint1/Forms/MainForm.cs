using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using BankSprint1.Domain;

namespace BankSprint1.Forms
{
    /// <summary>
    /// Main banking screen.
    /// IMPORTANT: This form is "dumb" – it only collects user input and
    /// formats data returned by the Domain classes. No banking calculation
    /// (interest, fees, overdraft check) is performed here.
    /// </summary>
    public partial class MainForm : Form
    {
        // Two demo principals so the role-toggle is meaningful at runtime.
        private readonly Customer _customer = new("100001", "Aroha Ngata", "aroha@example.co.nz");
        private readonly Staff    _staff    = new("900001", "Sione Tane",  "sione@kowhaibank.co.nz");

        private Person  _activePerson = null!;
        private Account _activeAccount = null!;

        public MainForm()
        {
            InitializeComponent();
            _activePerson  = _customer;
            _activeAccount = _customer.Accounts[0];
            RefreshAccountList();
            RefreshActiveAccountView();
            LogLine($"Signed in as {_activePerson.Role} – {_activePerson.Name} (#{_activePerson.CustomerNumber}).");
        }

        // ---------------------------------------------------------------------
        //  Event handlers – all logic delegated to the Domain layer
        // ---------------------------------------------------------------------

        private void OnRoleToggleChanged(object? sender, EventArgs e)
        {
            _activePerson = roleToggleStaff.Checked ? (Person)_staff : _customer;
            RefreshAccountList();
            _activeAccount = ActiveAccounts()[0];
            accountList.SelectedIndex = 0;
            RefreshActiveAccountView();
            LogLine($"Switched role → {_activePerson.Role}: {_activePerson.Name} (fee multiplier ×{_activePerson.FeeMultiplier:F2}).");
        }

        private void OnAccountSelected(object? sender, EventArgs e)
        {
            int idx = accountList.SelectedIndex;
            if (idx < 0) return;
            _activeAccount = ActiveAccounts()[idx];
            RefreshActiveAccountView();
        }

        private void OnDepositClicked(object? sender, EventArgs e)
        {
            if (!TryReadAmount(out decimal amount)) return;
            _activeAccount.Deposit(amount);
            AfterTransaction("Deposit", amount);
        }

        private void OnWithdrawClicked(object? sender, EventArgs e)
        {
            if (!TryReadAmount(out decimal amount)) return;
            _activeAccount.Withdraw(amount);
            AfterTransaction("Withdraw", amount);
        }

        private void OnInterestClicked(object? sender, EventArgs e)
        {
            decimal interest = _activeAccount.CalculateInterest();
            AfterTransaction("Interest", interest);
        }

        // ---------------------------------------------------------------------
        //  Helpers (display only – no business rules here)
        // ---------------------------------------------------------------------

        private System.Collections.Generic.IReadOnlyList<Account> ActiveAccounts()
            => _activePerson is Customer c ? c.Accounts : ((Staff)_activePerson).Accounts;

        private void RefreshAccountList()
        {
            accountList.BeginUpdate();
            accountList.Items.Clear();
            foreach (Account a in ActiveAccounts())
                accountList.Items.Add($"{a.AccountName}  ({a.AccountId})");
            accountList.EndUpdate();
            if (accountList.Items.Count > 0)
                accountList.SelectedIndex = 0;
        }

        private void RefreshActiveAccountView()
        {
            accountNameLabel.Text = _activeAccount.AccountName + " Account";
            accountIdLabel.Text   = _activeAccount.AccountId;
            balanceLabel.Text     = _activeAccount.Balance.ToString("C2", CultureInfo.GetCultureInfo("en-NZ"));
            balanceLabel.ForeColor = _activeAccount.Balance < 0 ? Color.Salmon : Color.FromArgb(212, 175, 55);
            statusLabel.Text      = _activeAccount.LastTransactionStatus;
            ownerLabel.Text       = $"{_activePerson.Name}  •  {_activePerson.Role}  •  ×{_activePerson.FeeMultiplier:F2} fees";
        }

        private bool TryReadAmount(out decimal amount)
        {
            if (!decimal.TryParse(amountInput.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            {
                LogLine("Input error: please enter a valid numeric amount.");
                amount = 0m;
                return false;
            }
            return true;
        }

        private void AfterTransaction(string label, decimal amount)
        {
            RefreshActiveAccountView();
            LogLine($"[{DateTime.Now:HH:mm:ss}] {label} ${amount:F2} on {_activeAccount.AccountName} → {_activeAccount.LastTransactionStatus}  (Balance: ${_activeAccount.Balance:F2})");
            amountInput.Clear();
            amountInput.Focus();
        }

        private void LogLine(string text)
        {
            historyList.Items.Insert(0, text);
        }
    }
}
