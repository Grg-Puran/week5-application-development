namespace OOPPrinciples
{

    class Program
    {
        static void Main()
        {
            // Add Task 1 to Task 5 here, in this order.
            // ---- Task 1 ----
                BankAccount account = new BankAccount("ACC-1001", 500);
                Console.WriteLine($"Account: {account.AccountNumber}, Balance: {account.Balance:C}");

                account.Deposit(250);
                account.Withdraw(100);
                account.Withdraw(1000);   // should be rejected
                account.Deposit(-50);     // should be rejected

                Console.WriteLine($"Final balance: {account.Balance:C}");
                Console.WriteLine();

        }
    }
}
