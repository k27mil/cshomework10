using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

enum AccountType
{
    Current,
    Savings
}

class BankAccount
{
    private static int lastNumber = 0;

    private int number;
    private decimal balance;
    private AccountType type;

    internal BankAccount() : this(0m, AccountType.Current)
    {
    }

    internal BankAccount(decimal balance) : this(balance, AccountType.Current)
    {
    }

    internal BankAccount(AccountType type) : this(0m, type)
    {
    }

    internal BankAccount(decimal balance, AccountType type)
    {
        lastNumber++;
        this.number = lastNumber;
        this.balance = balance;
        this.type = type;
    }

    public int Number
    {
        get { return number; }
    }

    public override string ToString()
    {
        return "Счет №" + number + ", тип: " + type + ", баланс: " + balance;
    }
}

static class AccountFactory
{
    private static Hashtable accounts = new Hashtable();

    public static int CreateAccount()
    {
        return Add(new BankAccount());
    }

    public static int CreateAccount(decimal balance)
    {
        return Add(new BankAccount(balance));
    }

    public static int CreateAccount(AccountType type)
    {
        return Add(new BankAccount(type));
    }

    public static int CreateAccount(decimal balance, AccountType type)
    {
        return Add(new BankAccount(balance, type));
    }

    public static bool CloseAccount(int number)
    {
        if (!accounts.ContainsKey(number))
        {
            return false;
        }
        accounts.Remove(number);
        return true;
    }

    public static BankAccount GetAccount(int number)
    {
        return (BankAccount)accounts[number];
    }

    private static int Add(BankAccount account)
    {
        accounts.Add(account.Number, account);
        return account.Number;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Упражнение 11.1. Фабрика банковских счетов (действий от пользователя не требуется).");

        int a = AccountFactory.CreateAccount();
        int b = AccountFactory.CreateAccount(1000m);
        int c = AccountFactory.CreateAccount(AccountType.Savings);
        int d = AccountFactory.CreateAccount(5000m, AccountType.Savings);

        Console.WriteLine("Созданы счета: " + a + ", " + b + ", " + c + ", " + d);
        Console.WriteLine(AccountFactory.GetAccount(d));
        Console.WriteLine("Закрытие счета " + b + ": " + AccountFactory.CloseAccount(b));
        Console.WriteLine("Повторное закрытие счета " + b + ": " + AccountFactory.CloseAccount(b));
    }
}
