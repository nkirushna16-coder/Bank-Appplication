namespace banking_app_chat
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Create object
            Accdetails user = new Accdetails();

            user.openmessage();

            // User Input
            Console.Write("Enter your name: ");
            user.accname = Console.ReadLine();

            Console.WriteLine("Welcome to " + user.accname);

            bool running = true;

            // Repeat Menu
            while (running)
            {
                user.repetmenu();

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        user.showdvivw();
                        break;

                    case 2:
                        user.addDital();
                        break;

                    case 3:
                        user.showdeposit();
                        break;

                    case 4:
                        user.showwith();
                        break;

                    case 5:
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Thank You For Using NK Bank App");
                        Console.ResetColor();
                        running = false;
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid Option");
                        Console.ResetColor();
                        break;
                }

                // Pause before menu
                if (running)
                {
                    Console.WriteLine("_______________________________");
                    Console.WriteLine("Press any key to return menu...");
                    Console.ReadKey();
                }
            }
        }

        public class Accdetails
        {
            public string Bname = "NK Bank";
            public string accname = "King";
            public int accnumber = 16042004;
            public decimal accbalance = 0;

            public void openmessage()
            {
                Console.WriteLine("===============================");
                Console.WriteLine("         NK BANK APP           ");
                Console.WriteLine("===============================");
            }

            public void showdvivw()
            {
                Console.Clear();
                Console.WriteLine("===============================");
                Console.WriteLine("------ VIEW ACCOUNT ------");
                Console.WriteLine("===============================");
                Console.WriteLine("Bank Name : " + Bname);
                Console.WriteLine("Holder    : " + accname);
                Console.WriteLine("AccountNo : " + accnumber);
                Console.WriteLine("Balance   : " + accbalance);
            }

            public void showmenu()
            {
                Console.WriteLine("1. View Account");
                Console.WriteLine("2. Check Balance");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Withdraw");
                Console.WriteLine("5. Exit");

                Console.WriteLine("+++++++++++++++++++++++++++++++");
            }

            public void repetmenu()
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.DarkCyan;

                Console.WriteLine("===============================");
                Console.WriteLine("         NK BANK APP           ");
                Console.WriteLine("===============================");

                Console.ResetColor();

                Console.WriteLine("===============================");
                Console.WriteLine("        NK BANK MENU           ");
                Console.WriteLine("===============================");

                showmenu();

                Console.Write("Choose an option: ");
            }

            public void addDital()
            {
                Console.Clear();

                Console.WriteLine("===============================");
                Console.WriteLine("------ CHECK BALANCE ------");
                Console.WriteLine("===============================");

                Console.WriteLine("Account Balance : " + accbalance);
            }

            public void showdeposit()
            {
                Console.Clear();

                Console.WriteLine("===============================");
                Console.WriteLine("------ DEPOSIT ------");
                Console.WriteLine("===============================");

                Console.Write("Enter deposit amount: ");

                decimal cash = Convert.ToDecimal(Console.ReadLine());

                if (cash > 0)
                {
                    accbalance += cash;

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Deposit Successful");
                    Console.ResetColor();

                    Console.WriteLine("New Balance : " + accbalance);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid Deposit Amount");
                    Console.ResetColor();
                }
            }

            public void showwith()
            {
                Console.Clear();

                Console.WriteLine("===============================");
                Console.WriteLine("---------- WITHDRAW -----------");
                Console.WriteLine("===============================");

                Console.Write("Enter withdraw amount: ");

                decimal dow = Convert.ToDecimal(Console.ReadLine());

                if (dow > 0)
                {
                    if (accbalance >= dow)
                    {
                        accbalance -= dow;

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Withdraw Successful");
                        Console.ResetColor();

                        Console.WriteLine("Remaining Balance : " + accbalance);
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Insufficient Balance");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Enter a valid amount");
                    Console.ResetColor();
                }
            }
        }
    }
}
