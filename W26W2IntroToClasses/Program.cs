namespace W26W2IntroToClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product p1 = new Product();
            Product p2 = new Product(101, "Laptop", 1200);

            Product p3 = new();
            //var p4 = new();
            var p5 = new Product();
        }
    }
}
