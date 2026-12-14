SavingsAccount account = new SavingsAccount();

// Egenskaper som ärvs från BankAccount.
account.Owner = "Shafiq";
account.Balance = 5000;

// Sparkontots egen egenskap.
account.InterestRate = 5;

Console.WriteLine("Saldo före ränta:");
account.ShowBalance();

// Sparkontots egen metod.
account.AddInterest();

Console.WriteLine("Saldo efter ränta:");
account.ShowBalance();