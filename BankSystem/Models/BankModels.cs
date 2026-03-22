using System;

namespace BankSystem.Models
{
    public interface ITransaction
    {
        void Execute(decimal amount);
    }

    public abstract class Account : ITransaction
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; protected set; }

        public Account(string accountNumber, decimal initialBalance = 0)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        // Implementation of ITransaction.Execute
        // According to the prompt, we need Withdraw as abstract. 
        // Execute can serve as Deposit.
        public virtual void Execute(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be greater than zero.");
            Balance += amount;
        }

        public abstract void Withdraw(decimal amount);
        
        public override string ToString()
        {
            return $"{AccountNumber} ({this.GetType().Name}) - {Balance:C}";
        }
    }

    public class SavingAccount : Account
    {
        public SavingAccount(string accountNumber, decimal initialBalance = 0) 
            : base(accountNumber, initialBalance)
        {
        }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdraw amount must be greater than zero.");
            
            if (Balance - amount < 0)
                throw new InvalidOperationException("Insufficient balance. Saving account cannot be overdrawn.");
            
            Balance -= amount;
        }
    }

    public class FixedAccount : Account
    {
        public int WithdrawCount { get; private set; }
        public const int MaxFreeWithdrawals = 2;
        public const decimal WithdrawalFee = 50.0m; // Example fee

        public FixedAccount(string accountNumber, decimal initialBalance = 0) 
            : base(accountNumber, initialBalance)
        {
            WithdrawCount = 0;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdraw amount must be greater than zero.");

            decimal totalDeduction = amount;
            decimal appliedFee = 0;

            if (WithdrawCount >= MaxFreeWithdrawals)
            {
                appliedFee = WithdrawalFee;
                totalDeduction += appliedFee;
            }

            if (Balance - totalDeduction < 0)
                throw new InvalidOperationException($"Insufficient balance to cover withdrawal of {amount:C} and fee of {appliedFee:C}.");

            Balance -= totalDeduction;
            WithdrawCount++;
        }
    }

    public class TransactionHistory
    {
        public DateTime TransactionDate { get; set; }
        public string AccountNumber { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public decimal Fee { get; set; }
        public decimal BalanceAfter { get; set; }

        public TransactionHistory(string accountNumber, string type, decimal amount, decimal fee, decimal balanceAfter)
        {
            TransactionDate = DateTime.Now;
            AccountNumber = accountNumber;
            Type = type;
            Amount = amount;
            Fee = fee;
            BalanceAfter = balanceAfter;
        }
    }
}
