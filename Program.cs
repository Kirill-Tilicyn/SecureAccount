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

                (bool isNumberValid, decimal number) operation = (false, 0M);

                if (selectedAction == MenuAction.Deposit || selectedAction == MenuAction.Withdraw)
                {
                    operation = GetNumberFromUser();

                    if (operation.isNumberValid == false)
                    {
                        Console.WriteLine("Введенное вами число не распознано!");
                        Console.WriteLine("Выполнение действия отменено!");

                        isUserNumberValid = operation.isNumberValid;
                    }
                }

                if (isUserNumberValid)
                {
                    bool hasOperationPerformed = false;
                    string balanceInfo = "";

                    switch (selectedAction)
                    {
                        case MenuAction.Deposit:
                            hasOperationPerformed = account.Deposit(operation.number);
                            break;
                        case MenuAction.Withdraw:
                            hasOperationPerformed = account.Withdraw(operation.number);
                            break;
                        case MenuAction.ShowBalance:
                            balanceInfo = account.ShowBalance();
                            break;
                        case MenuAction.Exit:
                            isAccountChanging = false;
                            break;
                        default:
                            Console.WriteLine("Действия под таким номером нет!");
                            break;
                    }

                    if (selectedAction == MenuAction.Deposit || selectedAction == MenuAction.Withdraw)
                    {
                        if (hasOperationPerformed)
                        {
                            Console.WriteLine("Операция выполнена успешно!");
                        }
                        else
                        {
                            Console.WriteLine("Операция не выполнена!");
                        }
                    }
                    else if (selectedAction == MenuAction.ShowBalance)
                    {
                        Console.WriteLine(balanceInfo);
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