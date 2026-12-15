using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    internal class ParametrosPorReferencia
    {

        public static void AlterarRef(ref int numero)
        {
            numero = numero + 1000;
        }

        public static void AlterarOut(out int numero1, out int numero2)
        {
            numero1 = 0;
            numero2 = 0;
            numero1 = numero1 + 5;
            numero2 = numero2 + 10;

        }
        public static void Executar()
        {
            int a = 3;
            AlterarRef(ref a); //fica claro que vc passou uma referencia
            Console.WriteLine(a);

            //int b;
            AlterarOut(out int b,out int c);
            Console.WriteLine($"{b} e {c}");

            //No out ele NÃO aproveita o valor passado fora do método, apenas dentro do métodos vc consegue
            // manipular os dados e gerar a saída deles, sendo (UniLateral)

        }
    }
}
