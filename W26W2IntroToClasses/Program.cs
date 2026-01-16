namespace W26W2IntroToClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product p1 = new Product();

            p1.SetId(102);
            Console.WriteLine(p1.GetId());

            p1.Name = "Mobile";
            Console.WriteLine(p1.Name);

            p1.Quantity = 5;
            Console.WriteLine(p1.Quantity);

            Product p2 = new Product(101, "Laptop", 1200);

            Product p3 = new();
            //var p4 = new();
            var p5 = new Product();


            Product p6 = new Product();
            p6.Name = "Tablet";
            p6.Price = 500;
            p6.Quantity = 5;


            Product p7 = new Product()
            {
                Name = "Keyboard",
                Price = 50,
                Quantity = 5
            };

            int[] arr = { 2, 43, 5, 65, 4, 3, 3 };



            // BankAccount example
            BankAccount myAcc = new BankAccount(500);
            Console.WriteLine("\n\nBalance = " + myAcc.Balance.ToString("C"));

            myAcc.Deposit(200);
            Console.WriteLine("Balance = " + myAcc.Balance.ToString("C"));

            try
            {
                myAcc.Withdraw(4000);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("Balance = " + myAcc.Balance.ToString("C"));
        }
    }
}
