namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator cal = new Calculator();
            cal.PrintWelcome();

            int addResult = cal.Add(5, 2);
            Console.WriteLine($"Addition Result: {addResult}");

            int multiplyResult = cal.Multiply(5, 2);
            Console.WriteLine($"Multiply Result: {multiplyResult}");

            int multiplyDefaultResult = cal.Multiply(7);
            Console.WriteLine($" Multiply Default Result: {multiplyDefaultResult}");
        }
    }
}
