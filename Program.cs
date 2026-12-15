using System.Reflection;

public interface ISupportsDeposit
{
    void Deposit(decimal amount);
}

// + ISupportsDeposit
public class BankAccount : ISupportsDeposit
{
    public string Owner { get; }
    private readonly string _pin;
    protected decimal _balance;

    public BankAccount(string owner, string pin, decimal balance = 0.0m)
    {
        if (balance < 0)
            throw new ArgumentException("Начальный баланс не может быть отрицательным");
        Owner = owner;
        _pin = pin;
        _balance = balance;
    }

    public decimal Balance => _balance;

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма пополнения должна быть больше нуля");
        _balance += amount;
    }

    public virtual void Withdraw(decimal amount, string pin)
    {
        if (!CheckPin(pin))
            throw new ArgumentException("Неверный ПИН-код");
        if (amount <= 0)
            throw new ArgumentException("Сумма снятия должна быть больше нуля");
        if (amount > _balance)
            throw new ArgumentException("Недостаточно средств на счёте");
        _balance -= amount;
    }

    public bool CheckPin(string pin) => pin == _pin;
}

public class SavingsAccount : BankAccount
{
    public static readonly decimal InterestRate = 0.10m;

    public SavingsAccount(string owner, string pin, decimal balance = 0.0m)
        : base(owner, pin, balance)
    {
    }

    public void AddInterest()
    {
        _balance += _balance * InterestRate;
    }

    public override void Withdraw(decimal amount, string pin)
    {
        if (amount > _balance / 2)
            throw new ArgumentException("С накопительного счёта нельзя снимать больше половины баланса за раз");
        base.Withdraw(amount, pin);
    }
}

public class Wallet : ISupportsDeposit
{
    public decimal Money { get; private set; }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма должна быть больше нуля");
        Money += amount;
    }
}

public static class Bank
{
    public static void Transfer(BankAccount source, ISupportsDeposit target, decimal amount, string pin)
    {
        source.Withdraw(amount, pin);
        target.Deposit(amount);
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("=== 1. Базовые операции (Иван) ===");
        var ivan = new BankAccount("Иван", "1234", 1000m);
        ivan.Deposit(500m);
        ivan.Withdraw(200m, "1234");
        Console.WriteLine($"Баланс Ивана: {ivan.Balance}");

        Console.WriteLine("\n=== 2. Накопительный счёт (Мария) ===");
        var maria = new SavingsAccount("Мария", "0000", 10000m);
        maria.AddInterest();
        Console.WriteLine($"Баланс после процентов: {maria.Balance}");

        try
        {
            maria.Withdraw(6000m, "0000");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"Ошибка снятия 6000: {e.Message}");
        }

        maria.Withdraw(5000m, "0000");
        Console.WriteLine($"Баланс после снятия 5000: {maria.Balance}");

        Console.WriteLine("\n=== 3. Перевод и Протокол (Wallet) ===");
        var wallet = new Wallet();
        Bank.Transfer(ivan, wallet, 300m, "1234");
        Console.WriteLine($"Баланс Ивана после перевода: {ivan.Balance}");
        Console.WriteLine($"Деньги в кошельке: {wallet.Money}");
        Console.WriteLine($"Wallet реализует ISupportsDeposit: {wallet is ISupportsDeposit}");

        // + перевод м-у банковскими счетами
        Console.WriteLine("\n=== 3b. Перевод между банковскими счетами ===");
        Console.WriteLine($"BankAccount реализует ISupportsDeposit: {ivan is ISupportsDeposit}");
        Console.WriteLine($"Баланс Ивана до перевода:   {ivan.Balance}");
        Console.WriteLine($"Баланс Марии до перевода:   {maria.Balance}");

        Bank.Transfer(ivan, maria, 400m, "1234");

        Console.WriteLine($"Баланс Ивана после перевода: {ivan.Balance}");
        Console.WriteLine($"Баланс Марии после перевода: {maria.Balance}");

        Console.WriteLine("\n=== 4. Обработка ошибок ===");
        try { ivan.Withdraw(100m, "9999"); } catch (Exception e) { Console.WriteLine($"Неверный ПИН: {e.Message}"); }
        try { ivan.Deposit(-50m); } catch (Exception e) { Console.WriteLine($"Отрицательное пополнение: {e.Message}"); }
        try { ivan.Withdraw(99999m, "1234"); } catch (Exception e) { Console.WriteLine($"Перерасход: {e.Message}"); }

        try
        {
            dynamic dynIvan = ivan;
            dynIvan.Balance = 100m;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Попытка изменения Balance: {e.Message}");
        }

        Console.WriteLine("\n=== 5. Наследование и Инкапсуляция ===");
        Console.WriteLine($"issubclass(SavingsAccount, BankAccount): {typeof(SavingsAccount).IsSubclassOf(typeof(BankAccount))}");
        Console.WriteLine($"isinstance(maria, BankAccount): {maria is BankAccount}");
        Console.WriteLine($"isinstance(ivan, SavingsAccount): {ivan is SavingsAccount}");

        try
        {
            Console.WriteLine($"Прямой доступ к _pin: {ivan.GetType().GetField("_pin", BindingFlags.NonPublic | BindingFlags.Instance)}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка: {e.Message}");
        }

        try
        {
            var pinField = typeof(BankAccount).GetField("_pin", BindingFlags.NonPublic | BindingFlags.Instance);
            Console.WriteLine($"Доступ через Reflection (аналог name mangling): {pinField?.GetValue(ivan)}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка: {e.Message}");
        }

        Console.WriteLine("\n=== 6. Проверка типов ===");
        Console.WriteLine("Success: no issues found (C# компилятор проверяет типы на этапе сборки)");
    }
}