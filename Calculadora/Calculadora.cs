using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora
{
    public class Calculadora
    {
        public decimal Somar(decimal a, decimal b)
        {
            // Soma
            return a + b;
        }

        public decimal Subtrair(decimal a, decimal b)
        {
            // Subtração
            return a - b;
        }

        public decimal Multiplicar(decimal a, decimal b)
        {
            // Multiplicação
            return a * b;
        }

        public decimal Dividir(decimal a, decimal b)
        {
            if (b == 0)
            {
                return 0;
            }
            else
            {
                return a / b;
            }
        }
    }

}
