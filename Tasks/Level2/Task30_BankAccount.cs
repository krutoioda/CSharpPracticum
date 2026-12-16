using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 30: BankAccount и своё исключение.</summary>
[TaskInfo(2, 30, "class : Exception")]
public class Task30_BankAccount : ITask
{
    /// <inheritdoc/>
    public string Title => "BankAccount и своё исключение";

    /// <inheritdoc/>
    public string Description => "Банковский счёт с собственным исключением.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Приватный баланс", "Deposit и Withdraw", "InsufficientFundsException", "Демонстрация с try/catch" };

    /// <inheritdoc/>
    public void Run()
    {
        var account = new BankAccount(1000m);
        account.Withdraw(300m);
        Console.WriteLine($"После снятия 300: {account.Balance}");

        try
        {
            account.Withdraw(5000m);
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine($"Баланс не изменился: {account.Balance}");
    }
}

/// <summary>Недостаточно средств на счёте.</summary>
public class InsufficientFundsException : Exception
{
    /// <summary>Создаёт исключение с описанием суммы.</summary>
    public InsufficientFundsException(decimal balance, decimal requested)
        : base($"Недостаточно средств: на счёте {balance}, запрошено {requested}.")
    {
    }
}

/// <summary>Банковский счёт.</summary>
public class BankAccount
{
    private decimal _balance;

    /// <summary>Создаёт счёт с начальным балансом.</summary>
    public BankAccount(decimal initialBalance = 0m) => _balance = initialBalance;

    /// <summary>Текущий баланс.</summary>
    public decimal Balance => _balance;

    /// <summary>Пополняет счёт.</summary>
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Сумма должна быть положительной.");
        _balance += amount;
    }

    /// <summary>Снимает деньги со счёта.</summary>
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Сумма должна быть положительной.");
        if (amount > _balance)
            throw new InsufficientFundsException(_balance, amount);
        _balance -= amount;
    }
}
