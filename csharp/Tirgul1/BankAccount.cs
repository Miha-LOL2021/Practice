namespace Name
{
   class BankAccount
    {
        private string ownersName;
        private string accountNumber;
        private double balance = 0;

        public BankAccount(string ownersName)
        {
            this.ownersName = ownersName;

            generateAccountNumber();
        }

        private void generateAccountNumber()
        {
            int rawNum = Random.Shared.Next(0, 100000000);
            accountNumber = rawNum.ToString("D8");
        }

        public void addORsubtractMoneyFromBalance(double num)
        {
            balance += num;

            if (balance < 0)
            {
                balance -= num;

                System.Console.WriteLine("The operation failed. There are insufficient funds in the account");
            }
        }

        public string getAccountNumber(string ownersName)
        {
            if(this.ownersName == ownersName)
            {
                return accountNumber;
            }

            System.Console.WriteLine("An account with this name does not exist");
            return null;
        }

        public string getOwnersName(string accountNumber)
        {
            if(this.accountNumber == accountNumber)
            {
                return this.ownersName;
            }

            System.Console.WriteLine("An account with this account number does not exist");
            return null;
        }

        public double getBalance(string ownersName, string accountNumber)
        {
            if(this.ownersName == ownersName && this.accountNumber == accountNumber)
            {
                return balance;
            }

            System.Console.WriteLine("An account with this name or account number does not exist");
            return -1;
        }

        public override string ToString()
        {
            return $"Owner's name: {ownersName}. Account number {accountNumber}. Balance {balance}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is BankAccount other)
            {
                return this.accountNumber == other.accountNumber;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(accountNumber);
        }
    } 
}