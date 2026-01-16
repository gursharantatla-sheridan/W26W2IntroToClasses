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
        }
    }
}
