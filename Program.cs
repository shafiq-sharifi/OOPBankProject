// Skapar objekt från konkreta subklasser.
BankAccount savings = new SavingsAccount
{
    Owner = "Shafiq",
    Balance = 10000
};

BankAccount checking = new CheckingAccount
{
    Owner = "Shafiq",
    Balance = 7500
};

// Anropar de implementerade metoderna.
savings.ShowBalance();
checking.ShowBalance();