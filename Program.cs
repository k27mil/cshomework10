using BankLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        int a = AccountFactory.CreateAccount();
        int b = AccountFactory.CreateAccount(1000m);
        int c = AccountFactory.CreateAccount(AccountType.Savings);
        int d = AccountFactory.CreateAccount(5000m, AccountType.Savings);

        Console.WriteLine("Созданы счета: " + a + ", " + b + ", " + c + ", " + d);
        Console.WriteLine(AccountFactory.GetAccount(d));
        Console.WriteLine("Закрытие счета " + b + ": " + AccountFactory.CloseAccount(b));
        Console.WriteLine("Сборка класса BankAccount: " + typeof(BankAccount).Assembly.GetName().Name);
    }
}
