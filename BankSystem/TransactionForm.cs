using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankSystem
{
    public partial class TransactionForm : Form
    {
        public decimal Amount { get; private set; }
        public bool IsDeposit { get; private set; }

        private NumericUpDown numAmount;
        private RadioButton rdoDeposit;
        private RadioButton rdoWithdraw;
        private Button btnOk;
        private Button btnCancel;

        public TransactionForm(string accountNumber)
        {
            Text = $"Transaction for {accountNumber}";
            Size = new Size(320, 200);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            Label lblType = new Label { Text = "Transaction Type:", Location = new Point(20, 20), AutoSize = true };
            rdoDeposit = new RadioButton { Text = "Deposit", Location = new Point(140, 18), Checked = true };
            rdoWithdraw = new RadioButton { Text = "Withdraw", Location = new Point(220, 18) };

            Label lblAmount = new Label { Text = "Amount:", Location = new Point(20, 60), AutoSize = true };
            numAmount = new NumericUpDown 
            { 
                Location = new Point(140, 58), 
                Maximum = 1000000000, 
                DecimalPlaces = 2, 
                Width = 140 
            };

            btnOk = new Button { Text = "OK", Location = new Point(140, 110), DialogResult = DialogResult.OK, Width = 65 };
            btnCancel = new Button { Text = "Cancel", Location = new Point(215, 110), DialogResult = DialogResult.Cancel, Width = 65 };

            Controls.Add(lblType);
            Controls.Add(rdoDeposit);
            Controls.Add(rdoWithdraw);
            Controls.Add(lblAmount);
            Controls.Add(numAmount);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            btnOk.Click += (s, e) =>
            {
                Amount = numAmount.Value;
                IsDeposit = rdoDeposit.Checked;
            };
        }
    }
}
