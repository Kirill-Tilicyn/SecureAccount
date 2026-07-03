using System;

namespace SecureAccount
{
    public class BankAccount
    {
        private decimal _balance;

        public BankAccount()
        {
            _balance = 0;
        }

        public bool Deposit(decimal userNumber)
        {
            if (userNumber <= 0)
            {
                return false;
            }

            _balance += userNumber;
            return true;
        }

        public bool Withdraw(decimal userNumber)
        {
            if (_balance <= userNumber && userNumber <= 0)
            {
                return false;
            }

            _balance -= userNumber;
            return true;
        }

        public string ShowBalance()
        {
            return $"Ваш баланс: {_balance}";
        }
    }
}