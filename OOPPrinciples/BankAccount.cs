namespace OOPPrinciples
{
    public class BankAccount
    {
        // TODO 1: private string accountNumber; private double balance;
        private string accountNumber;
        private double balance;
        // TODO 2: constructor taking accountNumber and opening balance (validate balance)
        public BankAccount(string accountNumber, double openingBalance)
        {
            this.accountNumber = accountNumber;
            if (openingBalance < 0)
                throw new ArgumentException("Opening balance cannot be negative.");
            this.balance = openingBalance;
        }
        // TODO 3: public string AccountNumber { get; }
        public string AccountNumber
        {
            get { return accountNumber; }
        }
        // TODO 4: public double Balance { get; private set; } with validation in set
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Balance cannot be negative.");
                balance = value;
            }
        }
        // TODO 5: Deposit(double amount) and Withdraw(double amount) with checks
        public void Deposit(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive.");
            Balance += amount;
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be positive.");
            if (amount > Balance)
                throw new InvalidOperationException("Insufficient funds for withdrawal.");
            Balance -= amount;
        }
        
    }
}
