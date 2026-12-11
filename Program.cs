using System;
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

    public BankAccount(decimal balance, AccountType type)
    {
        lastNumber++;
        this.number = lastNumber;
        this.balance = balance;
        this.type = type;
    }

    public override bool Equals(object obj)
    {
        BankAccount other = obj as BankAccount;
        if (other is null)
        {
            return false;
        }
        return balance == other.balance && type == other.type;
    }

    public override int GetHashCode()
    {
        return balance.GetHashCode() ^ type.GetHashCode();
    }

    public static bool operator ==(BankAccount a, BankAccount b)
    {
        if (a is null)
        {
            return b is null;
        }
        return a.Equals(b);
    }

    public static bool operator !=(BankAccount a, BankAccount b)
    {
        return !(a == b);
    }

    public override string ToString()
    {
        return "Счет №" + number + ", тип: " + type + ", баланс: " + balance;
    }
}

class Program
{
    static void Main()
    {
        BankAccount a1 = new BankAccount(1000m, AccountType.Savings);
        BankAccount a2 = new BankAccount(1000m, AccountType.Savings);
        BankAccount a3 = new BankAccount(500m, AccountType.Current);

        Console.WriteLine(a1);
        Console.WriteLine(a2);
        Console.WriteLine(a3);
        Console.WriteLine("a1 == a2: " + (a1 == a2));
        Console.WriteLine("a1 != a3: " + (a1 != a3));
        Console.WriteLine("a1.Equals(a3): " + a1.Equals(a3));
        Console.WriteLine("Хеш-коды a1 и a2 равны: " + (a1.GetHashCode() == a2.GetHashCode()));
    }
}
