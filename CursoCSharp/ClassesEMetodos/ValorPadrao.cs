using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    internal class ValorPadrao
    {
        public static int Somar(int a =1, int b=2)
        {
            return a + b;
        }

        public static void Executar()
        {
            Console.WriteLine(Somar());
            Console.WriteLine(Somar(30,30));

            //Valores padrão só são usado caso não seja passado nada.

        }
    }
}
    