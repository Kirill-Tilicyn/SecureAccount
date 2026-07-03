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

        public void Deposit()
        {
            (bool isUserNumberValid, decimal userNumber) operation = GetNumberFromUser();

            if (operation.isUserNumberValid)
            {
                if (operation.userNumber > 0)
                {
                    _balance += operation.userNumber;
                }
                else
                {
                    Console.WriteLine($"Невозможно пополнить баланс на сумму: {operation.userNumber}");
                }
            }
        }

        public void Withdraw()
        {
            (bool isUserNumberValid, decimal userNumber) operation = GetNumberFromUser();

            if (operation.isUserNumberValid)
            {
                if (_balance >= operation.userNumber && operation.userNumber >= 0)
                {
                    _balance -= operation.userNumber;
                }
                else
                {
                    Console.WriteLine($"Невозможно снять: {operation.userNumber}");
                }
            }
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Ваш баланс: {_balance}");
        }

        private (bool, decimal) GetNumberFromUser()
        {
            Console.Write("Введите число: ");
            string userNumberText = Console.ReadLine()?.Trim();
            bool isUserNumberValid = decimal.TryParse(userNumberText, out decimal userNumber);

            if (isUserNumberValid)
            {
                userNumber = Math.Round(userNumber, 2);

                return (isUserNumberValid, userNumber);
            }
            else
            {
                Console.WriteLine("Вы ввели некорректное число!");
            }

            decimal valueDefault = 0;

            return (isUserNumberValid, valueDefault);
        }
    }
}
