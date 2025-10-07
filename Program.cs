namespace PreNet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InputHandler inputHandler = new InputHandler();
            Calculator calculator = new Calculator(inputHandler);
            calculator.Run();
            int a = 5;
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine(a+b);
        }
    }
}
