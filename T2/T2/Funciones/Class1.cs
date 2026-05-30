using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2.Funciones
{
    public class Class1
    {
        public static double CalcularDescuento(double total)
        {
            if (total >= 500)
                return total * 0.10;
            else if (total >= 200)
                return total * 0.05;
            else
                return 0;
        }

        public static double ConvertirADolares(double total)
        {
            return total / 3.50;
        }
    }
}
