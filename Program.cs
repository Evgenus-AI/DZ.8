
using System;

enum AccountType
{
    Current,
    Savings
}

class BankAccount
{
    private static int nextNumber = 1;

    private int accountNumber;
    private decimal balance;
    private AccountType type;

    // Генерация номера счета
    private static int GenerateNumber()
    {
        return nextNumber++;
    }

    // Конструктор по умолчанию
    public BankAccount()
    {
        accountNumber = GenerateNumber();
        balance = 0;
        type = AccountType.Current;
    }

    // Конструктор для заполнения баланса
    public BankAccount(decimal balance)
    {
        accountNumber = GenerateNumber();
        this.balance = balance;
        type = AccountType.Current;
    }

    // Конструктор для заполнения типа счета
    public BankAccount(AccountType type)
    {
        accountNumber = GenerateNumber();
        balance = 0;
        this.type = type;
    }

    // Конструктор для заполнения баланса и типа счета
    public BankAccount(decimal balance, AccountType type)
    {
        accountNumber = GenerateNumber();
        this.balance = balance;
        this.type = type;
    }

    public int GetAccountNumber() { return accountNumber; }
    public decimal GetBalance() { return balance; }
    public AccountType GetAccountType() { return type; }

    public bool Deposit(decimal amount)
    {
        if (amount <= 0)
            return false;

        balance += amount;
        return true;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > balance)
            return false;

        balance -= amount;
        return true;
    }

    // Перевод с другого счета на текущий
    public bool Transfer(BankAccount from, decimal amount)
    {
        if (from == null)
            return false;

        if (!from.Withdraw(amount))
            return false;

        Deposit(amount);
        return true;
    }

    // Вывод информации о счете
    public void Print()
    {
        Console.WriteLine("Счёт №{0}, тип: {1}, баланс: {2}",
            accountNumber, type, balance);
    }
}

class Program
{
    static void Main()
    {
        // Создание счетов с помощью разных конструкторов
        BankAccount acc1 = new BankAccount(1000m, AccountType.Current);
        BankAccount acc2 = new BankAccount(500m, AccountType.Savings);

        acc1.Print();
        acc2.Print();

        Console.WriteLine("\nПеревод 300: " + acc2.Transfer(acc1, 300m));
        acc1.Print();
        acc2.Print();

        Console.WriteLine("\nПеревод 5000: " + acc2.Transfer(acc1, 5000m));
        acc1.Print();
        acc2.Print();
    }
}
