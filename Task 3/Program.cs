namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
        ParameterDemo demo = new ParameterDemo();
            //demonstrate ref parameter
            int num = 5;
            Console.WriteLine($"Original number: {num}");
            demo.Increase(ref num);
            Console.WriteLine($"Increased number: {num}");
            
            //demonstrate out parameter
            demo.GetFullName(out string fullname);
            Console.WriteLine($"Full name: {fullname}");

            //demonstrate params parameter
            int sum = demo.SumAll(1, 2, 3, 4, 5);
            Console.WriteLine($"Sum of all numbers: {sum}");
          

        }
    }
}
