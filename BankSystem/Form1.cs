using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BankSystem.Models;

namespace BankSystem;

public partial class Form1 : Form
{
    private List<Account> _accounts;
    private List<TransactionHistory> _transactionHistories;

    private ListView lvAccounts;
    private DataGridView dgvTransactions;
    private Button btnTransaction;
    private Button btnAddSampleAccounts;

    public Form1()
    {
        InitializeComponent();
        SetupData();
        SetupUI();
    }

    private void SetupData()
    {
        _accounts = new List<Account>();
        _transactionHistories = new List<TransactionHistory>();
    }

    private void SetupUI()
    {
        this.Text = "Bank Account Management System";
        this.Size = new Size(800, 600);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Account List View
        Label lblAccounts = new Label { Text = "Accounts", Location = new Point(20, 20), AutoSize = true, Font = new Font(Font, FontStyle.Bold) };
        lvAccounts = new ListView
        {
            Location = new Point(20, 40),
            Size = new Size(350, 180),
            View = View.Details,
            FullRowSelect = true,
            MultiSelect = false
        };
        lvAccounts.Columns.Add("Account Number", 120);
        lvAccounts.Columns.Add("Type", 100);
        lvAccounts.Columns.Add("Balance", 120);

        // Buttons
        btnAddSampleAccounts = new Button { Text = "Mock Accounts", Location = new Point(20, 230), Size = new Size(120, 35) };
        btnAddSampleAccounts.Click += BtnAddSampleAccounts_Click;

        btnTransaction = new Button { Text = "Transaction", Location = new Point(160, 230), Size = new Size(120, 35) };
        btnTransaction.Click += BtnTransaction_Click;

        // Transaction History Grid
        Label lblHistory = new Label { Text = "Transaction History", Location = new Point(20, 280), AutoSize = true, Font = new Font(Font, FontStyle.Bold) };
        dgvTransactions = new DataGridView
        {
            Location = new Point(20, 305),
            Size = new Size(740, 235),
            ReadOnly = true,
            AllowUserToAddRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        this.Controls.Add(lblAccounts);
        this.Controls.Add(lvAccounts);
        this.Controls.Add(btnAddSampleAccounts);
        this.Controls.Add(btnTransaction);
        this.Controls.Add(lblHistory);
        this.Controls.Add(dgvTransactions);
    }

    private void BtnAddSampleAccounts_Click(object sender, EventArgs e)
    {
        _accounts.Add(new SavingAccount("SAV-1001", 5000));
        _accounts.Add(new FixedAccount("FIX-9901", 10000));
        RefreshAccountList();
        btnAddSampleAccounts.Enabled = false;
    }

    private void RefreshAccountList()
    {
        lvAccounts.Items.Clear();
        foreach (var acc in _accounts)
        {
            var item = new ListViewItem(acc.AccountNumber);
            item.SubItems.Add(acc is SavingAccount ? "Saving" : "Fixed");
            item.SubItems.Add(acc.Balance.ToString("C"));
            item.Tag = acc;
            lvAccounts.Items.Add(item);
        }
    }

    private void RefreshHistoryGrid()
    {
        dgvTransactions.DataSource = null;
        dgvTransactions.DataSource = _transactionHistories.OrderByDescending(t => t.TransactionDate).ToList();
    }

    private void BtnTransaction_Click(object sender, EventArgs e)
    {
        if (lvAccounts.SelectedItems.Count == 0)
        {
            MessageBox.Show("Please select an account first.", "Selection Needed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var selectedAccount = (Account)lvAccounts.SelectedItems[0].Tag;

        using (var form = new TransactionForm(selectedAccount.AccountNumber))
        {
            if (form.ShowDialog() == DialogResult.OK)
            {
                decimal amount = form.Amount;
                if (amount <= 0)
                {
                    MessageBox.Show("Amount must be greater than zero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    decimal fee = 0;
                    if (form.IsDeposit)
                    {
                        selectedAccount.Execute(amount); // Using Execute from ITransaction as deposit
                        RecordTransaction(selectedAccount.AccountNumber, "Deposit", amount, 0, selectedAccount.Balance);
                    }
                    else
                    {
                        if (selectedAccount is FixedAccount fixedAcc)
                        {
                            if (fixedAcc.WithdrawCount >= FixedAccount.MaxFreeWithdrawals)
                            {
                                fee = FixedAccount.WithdrawalFee;
                                var res = MessageBox.Show($"Withdrawal limit reached. A fee of {fee:C} will be added. Proceed?", 
                                    "Fee Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                                
                                if (res != DialogResult.Yes) return;
                            }
                        }

                        selectedAccount.Withdraw(amount);
                        RecordTransaction(selectedAccount.AccountNumber, "Withdraw", amount, fee, selectedAccount.Balance);
                    }

                    RefreshAccountList();
                    RefreshHistoryGrid();
                    MessageBox.Show("Transaction performed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Transaction Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    private void RecordTransaction(string accNo, string type, decimal amount, decimal fee, decimal balance)
    {
        _transactionHistories.Add(new TransactionHistory(accNo, type, amount, fee, balance));
    }
}
