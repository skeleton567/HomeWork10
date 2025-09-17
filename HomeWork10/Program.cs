using HomeWork10;

var bank = new Bank();

var microFinance = new MicroFinance();
 
Console.WriteLine($"Can I get a loan? {(bank.CheckUserHistory() ? "Yes" : "No")}");
Console.WriteLine("Bank Loan Percent for 12 months on 1000: " + bank.CalculateLoanPercent(12, 1000));


Console.WriteLine($"Can I get a loan? {(microFinance.CheckUserHistory() ? "Yes" : "No")}");
Console.WriteLine("MicroFinance Loan Percent for 12 months on 1000: " + microFinance.CalculateLoanPercent(12, 1000));