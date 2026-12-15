using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturasDeControle
{
    class UsandoContinue
    {
        public static void Executar()
        {
            int intervalo = 50;
            Console.WriteLine("Numeros pares entre 1 e {0}", intervalo);

            for (int i = 1; i <= intervalo; i++)
            {
                if (i % 2 == 1)
                {
                    continue;
                }
                //O comando continue em C# pula o restante da iteração atual em um loop
                //(for, foreach, while, do-while), avançando diretamente para a próxima verificação de condição.

                Console.Write(i + " ");
            }

        }
    }
}
