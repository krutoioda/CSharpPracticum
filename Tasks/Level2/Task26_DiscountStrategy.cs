using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 26: Паттерн Стратегия (скидки).</summary>
[TaskInfo(2, 26, "interface, decimal")]
public class Task26_DiscountStrategy : ITask
{
    /// <inheritdoc/>
    public string Title => "Паттерн Стратегия (скидки)";

    /// <inheritdoc/>
    public string Description => "Калькулятор скидок через паттерн Стратегия.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "IDiscountStrategy.Apply", "NoDiscount, VipDiscount 10%, PromoDiscount 20%", "PriceCalculator принимает стратегию в конструкторе" };

    /// <inheritdoc/>
    public void Run()
    {
        decimal price = 1000m;
        foreach (IDiscountStrategy strategy in new IDiscountStrategy[] { new NoDiscount(), new VipDiscount(), new PromoDiscount() })
        {
            var calculator = new PriceCalculator(strategy);
            Console.WriteLine($"{strategy.GetType().Name,-14} {price} -> {calculator.Calculate(price)}");
        }
    }
}

/// <summary>Стратегия скидки.</summary>
public interface IDiscountStrategy
{
    /// <summary>Возвращает цену после скидки.</summary>
    decimal Apply(decimal price);
}

/// <summary>Без скидки.</summary>
public class NoDiscount : IDiscountStrategy
{
    /// <inheritdoc/>
    public decimal Apply(decimal price) => price;
}

/// <summary>Скидка 10% для VIP.</summary>
public class VipDiscount : IDiscountStrategy
{
    /// <inheritdoc/>
    public decimal Apply(decimal price) => price * 0.9m;
}

/// <summary>Промо-скидка 20%.</summary>
public class PromoDiscount : IDiscountStrategy
{
    /// <inheritdoc/>
    public decimal Apply(decimal price) => price * 0.8m;
}

/// <summary>Считает цену по выбранной стратегии.</summary>
public class PriceCalculator
{
    private readonly IDiscountStrategy _strategy;

    /// <summary>Создаёт калькулятор со стратегией.</summary>
    public PriceCalculator(IDiscountStrategy strategy) => _strategy = strategy;

    /// <summary>Считает итоговую цену.</summary>
    public decimal Calculate(decimal price) => _strategy.Apply(price);
}
