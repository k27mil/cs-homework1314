#define DEBUG_ACCOUNT

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cs_homework1314
{
    public enum AccountType
    {
        Current,
        Savings
    }

    public class BankTransaction
    {
        private decimal _amount;
        private DateTime _date;

        public decimal Amount
        {
            get { return _amount; }
        }

        public DateTime Date
        {
            get { return _date; }
        }

        public BankTransaction(decimal amount)
        {
            _amount = amount;
            _date = DateTime.Now;
        }
    }

    public class BankAccount
    {
        private static int _nextId = 1;

        private int _id;
        private decimal _balance;
        private AccountType _type;
        private string _holder;

        private List<BankTransaction> _transactions = new List<BankTransaction>();

        private static int GenerateId()
        {
            return _nextId++;
        }

        public void SetData(decimal balance, AccountType type)
        {
            _id = GenerateId();
            _balance = balance;
            _type = type;
            _holder = "";
        }

        public int Id
        {
            get { return _id; }
        }

        public AccountType Type
        {
            get { return _type; }
        }

        public string Holder
        {
            get { return _holder; }
            set { _holder = value; }
        }

        public decimal GetBalance()
        {
            return _balance;
        }

        public BankTransaction this[int index]
        {
            get { return _transactions[index]; }
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                _balance += amount;
                _transactions.Add(new BankTransaction(amount));
            }
        }

        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && _balance >= amount)
            {
                _balance -= amount;
                _transactions.Add(new BankTransaction(-amount));
                return true;
            }

            return false;
        }

        public void Print()
        {
            Console.WriteLine($"Счет: {_id} Тип: {_type} Баланс: {_balance} Владелец: {_holder}");
        }

        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine("Информация о банковском счете:");
            Console.WriteLine("Номер счета: " + _id);
            Console.WriteLine("Тип счета: " + _type);
            Console.WriteLine("Владелец: " + _holder);
            Console.WriteLine("Баланс: " + _balance);
        }
    }

    class Program
    {
        static void Main()
        {
            BankAccount account = new BankAccount();

            account.SetData(15000m, AccountType.Savings);
            account.Holder = "Иван";

            account.Deposit(2000m);
            account.Withdraw(1000m);

            account.Print();

            Console.WriteLine();

            account.DumpToScreen();
        }
    }
}
