namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create object
            BankAccount account = new BankAccount("3478901001", 545800);

            // Show account number
            Console.WriteLine("Account Number: " + account.AccountNumber);

            // Deposit
            account.Deposit(43000);

            // Withdraw
            account.Withdraw(14000);

            // Show final balance
            Console.WriteLine("Remaining Balance: " + account.Balance);
        }
    }
}
