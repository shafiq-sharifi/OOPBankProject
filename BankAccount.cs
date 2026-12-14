public class BankAccount
{
    public string Owner { get; set; } = "";
    public decimal Balance { get; set; }

    public void ShowBalance()
    {
        Console.WriteLine($"{Owner}: {Balance} kr");
    }
}