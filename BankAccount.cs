public class BankAccount
{
    public string Owner { get; set; } = "";
    public decimal Balance { get; set; }

    // Virtual gör att subklasser kan ändra metodens beteende.
    public virtual void ShowBalance()
    {
        Console.WriteLine($"Bankkonto: {Owner}, {Balance} kr");
    }
}