using System;
using System.Collections; 

enum AccountType
{
    Current,
    Savings
}

class BankTransaction
{
    // readonly: значение задаётся только в конструкторе и больше не меняется
    public readonly DateTime Date;
    public readonly decimal Amount;

    public BankTransaction(decimal amount)
    {
        Date = DateTime.Now; // текущая дата и время
        Amount = amount;     // + пополнение, - снятие
    }
}

class BankAccount
{
    private static int nextNumber = 1;

    private int accountNumber;
    private decimal balance;
    private AccountType type;

    // Закрытая очередь проводок этого счёта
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
        // Проводка создаётся после успешного изменения баланса
        transactions.Enqueue(new BankTransaction(amount));
        return true;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > balance)
            return false;

        balance -= amount;
        transactions.Enqueue(new BankTransaction(-amount)); // минус = снятие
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

    // Нужен только чтобы проверить, что очередь наполняется.
    // Очередь закрытая, снаружи её не увидеть, поэтому печатаем изнутри
    public void PrintTransactions()
    {
        foreach (BankTransaction t in transactions)
            Console.WriteLine("{0}: {1}", t.Date, t.Amount);
    }
}

class Program
{
    static void Main()
    {
        BankAccount acc = new BankAccount(1000m, AccountType.Current);

        acc.Deposit(200m);
        acc.Withdraw(50m);
        acc.Withdraw(99999m); // не пройдёт, проводки не будет

        acc.Print();
        acc.PrintTransactions(); 
    }
}