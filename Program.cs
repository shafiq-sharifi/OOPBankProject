BankAccount account = new BankAccount();

account.Owner = "Shafiq";

// Sätter in 5000 kr.
account.Deposit(5000);
account.ShowBalance();

// Tar ut 1500 kr.
account.Withdraw(1500);
account.ShowBalance();

// Testar ett uttag som överstiger saldot.
account.Withdraw(10000);

// Testar en ogiltig insättning.
account.Deposit(-500);

// Kontrollerar att saldot är oförändrat.
account.ShowBalance();