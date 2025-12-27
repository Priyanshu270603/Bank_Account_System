using System;
using System.Collections.Generic;
using System.Text;

namespace Bank_Account_System
{
    public class Account
    {
        public string? AccountNumber { get; set; }
        public string? OwnerName { get; set; }
        public decimal? Balance { get; set; }

        public Account(decimal amount)
        {
            Balance = amount;

        }

        public decimal? Deposit(decimal amount)
        {
            Balance = Balance + amount;
            return Balance;
        }

        public decimal? Withdraw(decimal amount)
        {
            if (Balance <= 0 || amount > Balance)
            {
                throw new Exception("Insufficient balance!!!");
            }
            Balance = Balance - amount;
            return Balance;
        }


    }
}
