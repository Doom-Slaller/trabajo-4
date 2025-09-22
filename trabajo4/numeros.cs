using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Intro
{
    internal static class Numeros
    {
        //hacemos una validacion de si un numero es par o impar
        public static bool espar(int numero)
        {
            return (numero % 2) == 0;
        }

        public static long factorial(int numero)
        {
            long resultado = 1;
            for (int i = 1; i <= numero; i++)
            {
                resultado *= i;
            }

            return resultado;
        }

        public static bool esprimo(int numero)
        {
            if (numero <= 1) return false;
            if (numero == 2) return true;


            for (int i = 2; i <= numero / 2; i++)
            {
                if (numero % i == 0)
                    return false;
            }

            return true;
        }
    }
}
