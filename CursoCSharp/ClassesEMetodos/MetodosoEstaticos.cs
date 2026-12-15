using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    public class CalculadoraEstatica
    {
        //Método de classe ou Método estatico !!!
        public static int Somar(int a, int b)
        {
            return a + b;
        }

        //Método de instância!!!
        public int Multiplicar(int a,int b)
        {
            return a * b;
        }
    }
    class MetodosoEstaticos
    {
        public static void Executar()
        {
            var resultado = CalculadoraEstatica.Somar(2, 2);
            Console.WriteLine("Resultado {0}", resultado);

            CalculadoraEstatica p1 = new CalculadoraEstatica();
            Console.WriteLine(p1.Multiplicar(3, 3));


        }
    }
}
