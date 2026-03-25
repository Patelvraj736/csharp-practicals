using System;
using System.Collections.Generic;
using System.Text;

namespace LiskovDemo.AbstractClass
{
    public abstract class Bank
    {
        protected double balance;
        public virtual void Deposit(double amount)
        {
            balance += amount;
            Console.WriteLine($"Deposit of Rs : {amount} and Current Balance is {balance}");
        }
        public abstract void Withdraw(double amount);
        /// <summary>
        /// get balance
        /// </summary>
        public double Getbalance()
        {
            return balance;
        }
    }
}
