using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PreNet
{
    internal class Division : IOperation
    {
        public char Symbol
        {
            get { return '/'; }
        }

        public double Execute(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Деление на ноль невозможно");
            }
            return a / b;
        }
    }
}
