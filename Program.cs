using System;

namespace SecureAccount
{
    internal class Program
    {
        private enum MenuAction
        {
            Deposit = 1,
            Withdraw = 2,
            ShowBalance = 3,
            Exit = 4
        }

        public static void Main(string[] args)
        {
            BankAccount account = new BankAccount();

            bool isAccountChanging = true;

            while (isAccountChanging)
            {
                Console.WriteLine("Выберите действие:");
                Console.WriteLine($"{(int)MenuAction.Deposit} - Положить деньги на счет.");
                Console.WriteLine($"{(int)MenuAction.Withdraw} - Снять деньги со счета.");
                Console.WriteLine($"{(int)MenuAction.ShowBalance} - Проверить баланс.");
                Console.WriteLine($"{(int)MenuAction.Exit} - Закончить работу");
                Console.Write("Номер действия: ");
                string userNumberText = Console.ReadLine()?.Trim();
                bool isUserNumberValid = int.TryParse(userNumberText, out int userNumber);

                Console.WriteLine();

                MenuAction selectedAction = (MenuAction)userNumber;

                (bool isUserNumberValid, decimal userNumber) operation = GetNumberFromUser();

                if (selectedAction == MenuAction.Deposit || selectedAction == MenuAction.Withdraw)
                {
                    if (operation.isUserNumberValid == false)
                    {
                        Console.WriteLine("Введенное вами число не распознано!");
                        Console.WriteLine("Выполнение действия отменено!");

                        isUserNumberValid = operation.isUserNumberValid;
                    }
                }

                if (isUserNumberValid)
                {
                    bool hasOperationPerformed = false;

                    switch (selectedAction)
                    {
                        case MenuAction.Deposit:
                            hasOperationPerformed = account.Deposit(operation.userNumber);
                            break;
                        case MenuAction.Withdraw:
                            hasOperationPerformed = account.Withdraw(operation.userNumber);
                            break;
                        case MenuAction.ShowBalance:
                            string balanceInfo = account.ShowBalance();
                            break;
                        case MenuAction.Exit:
                            isAccountChanging = false;
                            break;
                        default:
                            Console.WriteLine("Действия под таким номером нет!");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Введите число!");
                }

                Console.WriteLine();
            }

            Console.WriteLine("Спасибо за использование нашей программы!");
            Console.ReadKey();
        }

        public static (bool, decimal) GetNumberFromUser()
        {
            Console.Write("Введите число: ");
            string userNumberText = Console.ReadLine()?.Trim();
            bool isUserNumberValid = decimal.TryParse(userNumberText, out decimal userNumber);

            if (isUserNumberValid == false)
            {
                decimal valueDefault = 0;

                return (isUserNumberValid, valueDefault);
            }

            userNumber = Math.Round(userNumber, 2);

            return (isUserNumberValid, userNumber);
        }
    }
}