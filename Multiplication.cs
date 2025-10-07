using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PreNet
{
    internal class Multiplication : IOperation
    {
        public char Symbol
        {
            get { return '*'; }
        }

        public double Execute(double a, double b)
        {
            return a * b;
        }
    }
}
