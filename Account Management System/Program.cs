namespace Account_Management_System
{
    class Transaction
    {
        public int id;
        public string type;
        public bool status;
        public double amount;
        public DateTime dateTime;
        public string senderName;
        public string reciverName;

        public Transaction(int id, string type, bool status, double amount, DateTime dateTime, string senderName, string reciverName)
        {
            this.id = id;
            this.type = type;
            this.status = status;
            this.amount = amount;
            this.dateTime = dateTime;
            this.senderName = senderName;
            this.reciverName = reciverName;
        }
    }

    class Account
    {
        double balance;
        string password;
        string phoneNumber;
        string id;
        string ownerName;
        int count;
        List<Transaction> transactions;

        public Account(string password, string phoneNumber, string id, string ownerName, int count = 0, double balance = 0)
        {
            this.password = password;
            this.phoneNumber = phoneNumber;
            this.id = id;
            this.ownerName = ownerName;
            this.count = count;
            this.balance = balance;
            this.transactions = new();
        }

        public bool Deposit(string phoneNumber, string password, double amount)
        {
            if (!ValidatePersonalInfo(phoneNumber, password))
                return false;

            if (amount < 0)
                return false;

            this.balance += amount;
            this.transactions.Add(new(1, "Deposit", true, amount, DateTime.UtcNow, "none", "none"));
            return true;
        }

        public bool Withdraw(string phoneNumber, string password, double amount)
        {
            if (!ValidatePersonalInfo(phoneNumber, password))
                return false;

            if (this.balance < amount)
                return false;

            const double fee = 0.01;

            this.balance -= amount + (amount * fee);
            this.transactions.Add(new(1, "Withdraw", true, amount, DateTime.UtcNow, "none", "none"));
            return true;
        }

        public bool Transfer(string phoneNumber, string password, double amount, Account des)
        {
            if (!ValidatePersonalInfo(phoneNumber, password))
                return false;

            if (this.balance < amount)
                return false;

            const double fee = 1;

            this.balance -= amount + fee;
            des.balance += amount;

            this.transactions.Add(new(1, "Transfer", true, amount, DateTime.UtcNow, this.ownerName, des.ownerName));

            des.transactions.Add(new(1, "Transfer", true, amount, DateTime.UtcNow, this.ownerName, des.ownerName));

            return true;
        }

        public double GetBalance() => this.balance;

        public bool ChangePassword(string phoneNumber, string id, string newPassword)
        {
            if (phoneNumber != this.phoneNumber)
                return false;

            if (id != this.id)
                return false;

            this.password = newPassword;
            return true;
        }

        private bool ValidatePersonalInfo(string phoneNumber, string password)
        {
            if (phoneNumber != this.phoneNumber)
                return false;

            if (password != this.password)
                return false;

            return true;
        }

        public List<Transaction>? PrintDetails(string phoneNumber, string password)
        {
            if (!ValidatePersonalInfo(phoneNumber, password))
                return null;

            return this.transactions;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Account account1 = new("12345", "0101", "290", "Mohamed");
            Account account2 = new("54321", "0102", "291", "Ali");

            account1.Deposit("0101", "12345", 500);
            account2.Deposit("0102", "54321", 400); account1.Withdraw("0101", "12345", 200);
            account1.Transfer("0101", "12345", 100, account2);

            account1.ChangePassword("0101", "290", "45678");

            //Console.WriteLine("Account1: " + account1.GetBalance());
            //Console.WriteLine("Account2: " + account2.GetBalance());

            List<Transaction>? list = account1.PrintDetails("0101", "45678");
            if (list != null)
            {
                //int x = 1; // keyword
                //System.Int32 y = 2; // BCL

                for (int i = 0; i < list.Count; i++)
                {
                    Console.WriteLine(list[i].id);
                    Console.WriteLine(list[i].senderName);
                    Console.WriteLine(list[i].reciverName);
                    Console.WriteLine(list[i].type);
                    Console.WriteLine(list[i].dateTime);
                    Console.WriteLine(list[i].status);
                    Console.WriteLine("===========================");
                }
            }
        }
    }
}
