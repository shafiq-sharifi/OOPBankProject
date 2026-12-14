public abstract class BankAccount
{
    public string Owner { get; set; } = "";
    public decimal Balance { get; set; }

    // Abstrakt metod som subklasser måste implementera.
    public abstract void ShowBalance();
}