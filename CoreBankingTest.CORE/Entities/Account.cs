using CoreBankingTest.CORE.Enums;
using CoreBankingTest.CORE.Interfaces;
using CoreBankingTest.CORE.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CoreBankingTest.CORE.Entities
{
    public class Account :ISoftDelete
    {
        public AccountId AccountId { get; private set; }
        public AccountNumber AccountNumber { get; private set; }
        public AccountType AccountType { get; private set; }

        public Money Balance { get; private set; }

        public CustomerId  CustomerId{ get; private set; }

        public Customer Customer { get; private set; }


        public DateTime DateOpened { get; private set; }

        public bool IsActive { get; private set; }
        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public string? DeletedBy { get; private set; }
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();


        private readonly List<Transaction> _transactions = new();

        public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

        private Account () { }


        public Account (AccountNumber accountNumber, AccountType accountType, CustomerId customerId)
        {
            AccountId = AccountId.Create();
            AccountNumber = accountNumber;
            AccountType = accountType;
            CustomerId = customerId;
            Balance = new Money (0);
            DateOpened = DateTime.Now;
            IsActive = true;
        }


        public Transaction Deposit (Money amount , string description = "Deposit")
        {
            if (!IsActive)
                throw new InvalidOperationException("Cannot deposit to inactive account");

            if (amount.Amount<= 0)
            {
                throw new ArgumentException("Deposit amount must be positive");
            }

            Balance += amount;

            var transaction = new Transaction(
                accountId: AccountId,
                type: TransactionType.Deposit,
                amount: amount,
                description: description);

            _transactions.Add(transaction);
             return transaction;
        }


        public Transaction Withraw (Money amount, string description = "Withrawal")
        {
            if (!IsActive)
                throw new InvalidOperationException("Cannot withraw from inactive account");
            if (amount.Amount<= 0) 
                throw new ArgumentException("Withrawal amount must be positive");
            if (Balance.Amount < amount.Amount)
                throw new InvalidOperationException("Insufficient funds");


            if (AccountType == AccountType.Savings && _transactions.Count(t => t.Type ==
                TransactionType.Withrawal) >= 6)
                throw new InvalidOperationException("Savings account withrawal limit reached");


            Balance -= amount;

            var transaction = new Transaction (
                accountId : AccountId,
                type: TransactionType.Withrawal,
                amount: amount,
                description: description);

            _transactions.Add(transaction);
            return transaction;
        }

        public void CloseAccount()
        {
            if (Balance.Amount != 0)
                throw new InvalidOperationException("Cannot close account with non-zero balance");

            IsActive = false;
        }

        public void SoftDelete(string deletedBy)
        {
            if (Balance.Amount != 0)
                throw new InvalidOperationException("Cannot close account with non-zero balance");

            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
            DeletedBy = deletedBy;
        }
    }   
   
}
