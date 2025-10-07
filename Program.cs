namespace PreNet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InputHandler inputHandler = new InputHandler();
            Calculator calculator = new Calculator(inputHandler);
            calculator.Run();
        }
    }
}
