using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PreNet
{
    public class InputHandler
    {
        private readonly Dictionary<char, IOperation> operations;
        public InputHandler()
        {
            operations = new Dictionary<char, IOperation>
        {
            { '+', new Addition() },
            { '-', new Subtraction() },
            { '*', new Multiplication() },
            { '/', new Division() }
        };
        }
        public double GetNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                double number;
                if (double.TryParse(input, out number))
                {
                    return number;
                }
                Console.WriteLine("Ошибка: введите корректное число");
            }
        }

        public IOperation GetOperation()
        {
            while (true)
            {
                Console.Write("Выберите операцию (+, -, *, /): ");
                char input = Console.ReadKey().KeyChar;
                Console.WriteLine();

                IOperation selectedOperation;
                if (operations.TryGetValue(input, out selectedOperation))
                {
                    return selectedOperation;
                }
                Console.WriteLine("Ошибка: выберите корректную операцию (+, -, *, /)");
            }
        }

        public bool ShouldContinue()
        {
            Console.Write("Продолжить? (y/любая другая кнопка): ");
            string input = Console.ReadKey().KeyChar.ToString().ToLower();
            Console.WriteLine();
            return input == "y";
        }
    }
}
