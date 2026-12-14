// SavingsAccount ärver från BankAccount.
public class SavingsAccount : BankAccount
{
    // Sparkontots räntesats i procent.
    public decimal InterestRate { get; set; }

    // Beräknar räntan och lägger till den på saldot.
    public void AddInterest()
    {
        Balance += Balance * InterestRate / 100;
    }
}