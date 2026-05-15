using System.Drawing;
using System.Windows.Forms;

namespace BankSprint1.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // Brand palette
        private static readonly Color BrandNavy    = Color.FromArgb(10, 31, 68);   // #0A1F44
        private static readonly Color BrandNavyAlt = Color.FromArgb(18, 45, 92);   // sidebar hover
        private static readonly Color BrandGold    = Color.FromArgb(212, 175, 55); // #D4AF37
        private static readonly Color BrandIvory   = Color.FromArgb(245, 243, 235);
        private static readonly Color BrandSlate   = Color.FromArgb(60, 70, 90);

        // Controls
        private Panel sidebar = null!;
        private Label logoLabel = null!;
        private Label brandLabel = null!;
        private Label taglineLabel = null!;
        private CheckBox roleToggleStaff = null!;
        private Label roleHintLabel = null!;

        private Panel headerPanel = null!;
        private Label welcomeLabel = null!;
        private Label ownerLabel = null!;

        private Panel cardPanel = null!;
        private Label accountNameLabel = null!;
        private Label accountIdLabel = null!;
        private Label balanceCaptionLabel = null!;
        private Label balanceLabel = null!;
        private Label statusCaptionLabel = null!;
        private Label statusLabel = null!;

        private Label accountsHeaderLabel = null!;
        private ListBox accountList = null!;

        private Label actionsHeaderLabel = null!;
        private Label amountLabel = null!;
        private TextBox amountInput = null!;
        private Button depositButton = null!;
        private Button withdrawButton = null!;
        private Button interestButton = null!;

        private Label historyHeaderLabel = null!;
        private ListBox historyList = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();

            // ---------- Form ----------
            this.Text = "Kōwhai Bank – Account Manager";
            this.ClientSize = new Size(1100, 720);
            this.MinimumSize = new Size(1000, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = BrandIvory;
            this.Font = new Font("Segoe UI", 9.5F);
            this.DoubleBuffered = true;

            // ---------- Sidebar ----------
            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = BrandNavy
            };

            logoLabel = new Label
            {
                Text = "✦",
                Font = new Font("Segoe UI", 36F, FontStyle.Bold),
                ForeColor = BrandGold,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(80, 80),
                Location = new Point(24, 24)
            };

            brandLabel = new Label
            {
                Text = "KŌWHAI",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(110, 36)
            };

            taglineLabel = new Label
            {
                Text = "Banking, naturally.",
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = BrandGold,
                AutoSize = true,
                Location = new Point(112, 68)
            };

            roleHintLabel = new Label
            {
                Text = "ROLE",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = BrandGold,
                AutoSize = true,
                Location = new Point(28, 160)
            };

            roleToggleStaff = new CheckBox
            {
                Text = "  View as Bank Staff (50% fee discount)",
                ForeColor = Color.White,
                BackColor = BrandNavy,
                Appearance = Appearance.Normal,
                FlatStyle = FlatStyle.Flat,
                AutoSize = true,
                Location = new Point(28, 184),
                Font = new Font("Segoe UI", 9.5F)
            };
            roleToggleStaff.CheckedChanged += OnRoleToggleChanged;

            accountsHeaderLabel = new Label
            {
                Text = "ACCOUNTS",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = BrandGold,
                AutoSize = true,
                Location = new Point(28, 240)
            };

            accountList = new ListBox
            {
                Location = new Point(20, 264),
                Size = new Size(200, 130),
                BorderStyle = BorderStyle.None,
                BackColor = BrandNavyAlt,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                IntegralHeight = false,
                ItemHeight = 28
            };
            accountList.SelectedIndexChanged += OnAccountSelected;

            sidebar.Controls.Add(logoLabel);
            sidebar.Controls.Add(brandLabel);
            sidebar.Controls.Add(taglineLabel);
            sidebar.Controls.Add(roleHintLabel);
            sidebar.Controls.Add(roleToggleStaff);
            sidebar.Controls.Add(accountsHeaderLabel);
            sidebar.Controls.Add(accountList);

            // ---------- Header strip ----------
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = BrandIvory,
                Padding = new Padding(32, 18, 32, 0)
            };

            welcomeLabel = new Label
            {
                Text = "Account Overview",
                Font = new Font("Segoe UI Semibold", 18F),
                ForeColor = BrandNavy,
                AutoSize = true,
                Location = new Point(32, 18)
            };

            ownerLabel = new Label
            {
                Text = "–",
                Font = new Font("Segoe UI", 10F),
                ForeColor = BrandSlate,
                AutoSize = true,
                Location = new Point(34, 52)
            };

            headerPanel.Controls.Add(welcomeLabel);
            headerPanel.Controls.Add(ownerLabel);

            // ---------- Balance card ----------
            cardPanel = new Panel
            {
                Location = new Point(272, 100),
                Size = new Size(796, 180),
                BackColor = BrandNavy
            };

            accountNameLabel = new Label
            {
                Text = "Everyday Account",
                Font = new Font("Segoe UI Semibold", 16F),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(28, 22)
            };

            accountIdLabel = new Label
            {
                Text = "EVR-100001",
                Font = new Font("Consolas", 10F),
                ForeColor = BrandGold,
                AutoSize = true,
                Location = new Point(30, 56)
            };

            balanceCaptionLabel = new Label
            {
                Text = "AVAILABLE BALANCE",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = BrandGold,
                AutoSize = true,
                Location = new Point(28, 90)
            };

            balanceLabel = new Label
            {
                Text = "$0.00",
                Font = new Font("Segoe UI", 32F, FontStyle.Bold),
                ForeColor = BrandGold,
                AutoSize = true,
                Location = new Point(24, 108)
            };

            statusCaptionLabel = new Label
            {
                Text = "LAST TRANSACTION",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = BrandGold,
                AutoSize = true,
                Location = new Point(440, 90)
            };

            statusLabel = new Label
            {
                Text = "No transactions yet",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(340, 60),
                Location = new Point(440, 110)
            };

            cardPanel.Controls.Add(accountNameLabel);
            cardPanel.Controls.Add(accountIdLabel);
            cardPanel.Controls.Add(balanceCaptionLabel);
            cardPanel.Controls.Add(balanceLabel);
            cardPanel.Controls.Add(statusCaptionLabel);
            cardPanel.Controls.Add(statusLabel);

            // ---------- Actions row ----------
            actionsHeaderLabel = new Label
            {
                Text = "QUICK ACTIONS",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = BrandSlate,
                AutoSize = true,
                Location = new Point(272, 296)
            };

            amountLabel = new Label
            {
                Text = "Amount (NZD)",
                Font = new Font("Segoe UI", 9F),
                ForeColor = BrandSlate,
                AutoSize = true,
                Location = new Point(272, 322)
            };

            amountInput = new TextBox
            {
                Location = new Point(272, 344),
                Size = new Size(220, 32),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 12F),
                BackColor = Color.White,
                ForeColor = BrandNavy
            };

            depositButton = MakeButton("Deposit",   new Point(510, 342), BrandGold,  BrandNavy);
            depositButton.Click += OnDepositClicked;

            withdrawButton = MakeButton("Withdraw", new Point(660, 342), BrandNavy,  Color.White);
            withdrawButton.Click += OnWithdrawClicked;

            interestButton = MakeButton("Apply Interest", new Point(810, 342), Color.White, BrandNavy);
            interestButton.FlatAppearance.BorderColor = BrandNavy;
            interestButton.FlatAppearance.BorderSize = 1;
            interestButton.Click += OnInterestClicked;

            // ---------- History ----------
            historyHeaderLabel = new Label
            {
                Text = "TRANSACTION HISTORY",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = BrandSlate,
                AutoSize = true,
                Location = new Point(272, 410)
            };

            historyList = new ListBox
            {
                Location = new Point(272, 432),
                Size = new Size(796, 250),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = BrandNavy,
                Font = new Font("Consolas", 9.5F),
                IntegralHeight = false,
                ItemHeight = 22,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            // ---------- Layout assembly ----------
            this.Controls.Add(cardPanel);
            this.Controls.Add(actionsHeaderLabel);
            this.Controls.Add(amountLabel);
            this.Controls.Add(amountInput);
            this.Controls.Add(depositButton);
            this.Controls.Add(withdrawButton);
            this.Controls.Add(interestButton);
            this.Controls.Add(historyHeaderLabel);
            this.Controls.Add(historyList);
            this.Controls.Add(headerPanel);
            this.Controls.Add(sidebar);   // dock-left, add last so it wins z-order

            // Anchor balance card + history horizontally
            cardPanel.Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            historyList.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            this.ResumeLayout(false);
        }

        private static Button MakeButton(string text, Point location, Color back, Color fore)
        {
            var b = new Button
            {
                Text = text,
                Location = location,
                Size = new Size(140, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = fore,
                Font = new Font("Segoe UI Semibold", 10F),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }
}
