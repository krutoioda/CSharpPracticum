using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 24: ООП: Animal, Dog, Cat, Bird.</summary>
[TaskInfo(2, 24, "abstract, override")]
public class Task24_Animals : ITask
{
    /// <inheritdoc/>
    public string Title => "ООП: Animal, Dog, Cat, Bird";

    /// <inheritdoc/>
    public string Description => "Построить иерархию животных.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Абстрактный Animal с Name, MakeSound, ToString", "Dog, Cat, Bird", "Bird.Fly()", "Полиморфизм через List<Animal>" };

    /// <inheritdoc/>
    public void Run()
    {
        var animals = new List<Animal> { new Dog("Шарик"), new Cat("Мурка"), new Bird("Кеша") };
        foreach (Animal animal in animals)
        {
            Console.WriteLine($"{animal}: {animal.MakeSound()}");
            if (animal is Bird bird)
                bird.Fly();
        }
    }
}

/// <summary>Базовое животное.</summary>
public abstract class Animal
{
    /// <summary>Создаёт животное с именем.</summary>
    protected Animal(string name) => Name = name;

    /// <summary>Имя животного.</summary>
    public string Name { get; }

    /// <summary>Издаёт звук.</summary>
    public abstract string MakeSound();

    /// <inheritdoc/>
    public override string ToString() => $"{GetType().Name} по имени {Name}";
}

/// <summary>Собака.</summary>
public class Dog : Animal
{
    /// <summary>Создаёт собаку.</summary>
    public Dog(string name) : base(name) { }

    /// <inheritdoc/>
    public override string MakeSound() => "Гав!";
}

/// <summary>Кошка.</summary>
public class Cat : Animal
{
    /// <summary>Создаёт кошку.</summary>
    public Cat(string name) : base(name) { }

    /// <inheritdoc/>
    public override string MakeSound() => "Мяу!";
}

/// <summary>Птица.</summary>
public class Bird : Animal
{
    /// <summary>Создаёт птицу.</summary>
    public Bird(string name) : base(name) { }

    /// <inheritdoc/>
    public override string MakeSound() => "Чирик!";

    /// <summary>Летит.</summary>
    public void Fly() => Console.WriteLine($"{Name} улетает.");
}
