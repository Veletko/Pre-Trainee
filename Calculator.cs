using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PreNet
{
    public class Calculator
    {
        private InputHandler InputHandler { get; set; }

        public Calculator(InputHandler inputHandler)
        {
            InputHandler = inputHandler;
        }

        public void Run()
        {
            while (true)
            {
                try
                {
                    double num1 = InputHandler.GetNumber("Введите первое число: ");
                    IOperation operation = InputHandler.GetOperation();
                    double num2 = InputHandler.GetNumber("Введите второе число: ");

                    double result = operation.Execute(num1, num2);
                    Console.WriteLine("Результат: " + num1 + " " + operation.Symbol + " " + num2 + " = " + result);
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Произошла ошибка: " + ex.Message);
                }

                if (!InputHandler.ShouldContinue())
                {
                    break;
                }
                Console.WriteLine();
            }
        }
    }
}
