// Skapar en lista med olika typer av bankkonton.
List<BankAccount> accounts = new List<BankAccount>
{
    new BankAccount { Owner = "Shafiq", Balance = 5000 },
    new SavingsAccount { Owner = "Shafiq", Balance = 10000 },
    new CheckingAccount { Owner = "Shafiq", Balance = 7500 }
};

// Polymorfism: samma metod ger olika resultat
// beroende på objektets faktiska typ.
foreach (BankAccount account in accounts)
{
    account.ShowBalance();
}