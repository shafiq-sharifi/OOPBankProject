public class BankAccount
{
    public string Owner { get; set; } = "";

    // Privat fält som skyddar kontots saldo.
    private decimal _balance;

    // Saldot kan läsas men inte ändras direkt utifrån.
    public decimal Balance => _balance;

    // Insättning av pengar.
    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            _balance += amount;
        }
        else
        {
            Console.WriteLine("Ogiltigt belopp.");
        }
    }

    // Uttag med kontroll av belopp och saldo.
    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= _balance)
        {
            _balance -= amount;
        }
        else
        {
            Console.WriteLine("Uttag nekades.");
        }
    }

    public void ShowBalance()
    {
        Console.WriteLine($"{Owner}: {Balance} kr");
    }
}