public class CheckingAccount : BankAccount
{
    // Implementerar den abstrakta metoden.
    public override void ShowBalance()
    {
        Console.WriteLine($"Lönekonto: {Owner}, {Balance} kr");
    }
}