public class SavingsAccount : BankAccount
{
    // Override ger sparkontot ett eget beteende.
    public override void ShowBalance()
    {
        Console.WriteLine($"Sparkonto: {Owner}, {Balance} kr");
    }
}