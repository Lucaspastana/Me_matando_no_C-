using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturasDeControle
{
     class EstruturaIfElseIf
    {
        public static void Executar()
        {
            Console.WriteLine("Digite uma nota por favor:");

            String dado = Console.ReadLine();

            Double.TryParse(dado,  out Double nota);
            if(nota >= 9)
            {
                Console.WriteLine("Passou de prime");
            } else if( nota >= 7)
            {
                Console.WriteLine("Média");
            }
        }
    }
}
