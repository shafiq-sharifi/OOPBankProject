public class SavingsAccount : BankAccount
{
    // Implementerar den abstrakta metoden.
    public override void ShowBalance()
    {
        Console.WriteLine($"Sparkonto: {Owner}, {Balance} kr");
    }
}