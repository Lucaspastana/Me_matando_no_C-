using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturasDeControle
{
    class Break
    {
        public static void Executar()
        {
            Random random = new Random();
            int numero = random.Next(1, 51);

            for (int i = 0; i <= 50; i++)
            {
                Console.Write($"Esse é o numero que queremos ? {i}");
                if (i == numero)
                {
                    Console.WriteLine("Sim");
                    break;  // aqui o BREAK é responsavel de para o código quando a setença for verdadeira e seguir para o proximo bloco
                }
                else
                {
                    Console.WriteLine("Não");
                }
            }

            Console.WriteLine("Fim");
        }
    }
}
