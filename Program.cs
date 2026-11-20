using System;
using System.Collections;
using System.IO; 

enum AccountType
{
    Current,
    Savings
}

class BankTransaction
{
    public readonly DateTime Date;
    public readonly decimal Amount;

    public BankTransaction(decimal amount)
    {
        Date = DateTime.Now;
        Amount = amount;
    }
}

// IDisposable нужен, чтобы можно было использовать оператор using
class BankAccount : IDisposable
{
    private static int nextNumber = 1;

    private int accountNumber;
    private decimal balance;
    private AccountType type;
    private Queue transactions = new Queue();

    private static int GenerateNumber()
    {
        return nextNumber++;
    }

    public BankAccount()
    {
        accountNumber = GenerateNumber();
        balance = 0;
        type = AccountType.Current;
    }

    public BankAccount(decimal balance)
    {
        accountNumber = GenerateNumber();
        this.balance = balance;
        type = AccountType.Current;
    }

    public BankAccount(AccountType type)
    {
        accountNumber = GenerateNumber();
        balance = 0;
        this.type = type;
    }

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
        transactions.Enqueue(new BankTransaction(amount));
        return true;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > balance)
            return false;

        balance -= amount;
        transactions.Enqueue(new BankTransaction(-amount));
        return true;
    }

    public bool Transfer(BankAccount from, decimal amount)
    {
        if (from == null)
            return false;

        if (!from.Withdraw(amount))
            return false;

        Deposit(amount);
        return true;
    }

    public void Print()
    {
        Console.WriteLine("Счёт №{0}, тип: {1}, баланс: {2}",
            accountNumber, type, balance);
    }

    // Записывает проводки из очереди в файл
    public void Dispose()
    {
        StreamWriter writer = new StreamWriter("account_" + accountNumber + ".txt");

        foreach (BankTransaction t in transactions)
            writer.WriteLine("{0} {1}", t.Date, t.Amount);

        writer.Close(); // закрываем файл, иначе данные могут не дописаться

        // Сообщаем системе: метод завершения для этого объекта вызывать не нужно
        GC.SuppressFinalize(this);
    }
}

class Program
{
    static void Main()
    {
        // В конце блока using автоматически вызывается Dispose()
        using (BankAccount acc = new BankAccount(1000m, AccountType.Current))
        {
            acc.Deposit(200m);
            acc.Withdraw(50m);
            acc.Print();
        }

        Console.WriteLine("Готово, смотри файл account_1.txt рядом с .exe (bin/Debug/...)");
    }
}