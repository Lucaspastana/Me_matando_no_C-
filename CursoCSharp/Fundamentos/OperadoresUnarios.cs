using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos
{
    internal class OperadoresUnarios
    {
        public static void Executar()
        {
            var valorNegativo = -5;
            var numero1 = 2;
            var numero2 = 3;
            var booleano = true;

            Console.WriteLine(-valorNegativo); // inverte o sinal de positivo ou para negativo
            Console.WriteLine(!booleano); // inverte a logica

            numero1++;
            Console.WriteLine(numero1); //incremento

            --numero2;
            Console.WriteLine(numero2);//decremento

            /* Quando coloca o ++ depois da variavel você fala que: (Não tem pressa para incrementar (ou decrementar) o valor da variavel
             * Já quando coloca a forma pré-fixada a precendencia é maior para realizar a operação
             * */

            Console.WriteLine(numero1++ == --numero2);

            Console.WriteLine($"{numero1} {numero2}");
        }
    }
}
