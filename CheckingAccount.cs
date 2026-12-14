public class CheckingAccount : BankAccount
{
    // Override ger lönekontot ett eget beteende.
    public override void ShowBalance()
    {
        Console.WriteLine($"Lönekonto: {Owner}, {Balance} kr");
    }
}