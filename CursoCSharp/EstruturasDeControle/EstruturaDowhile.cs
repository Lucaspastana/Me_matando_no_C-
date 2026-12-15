using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturasDeControle
{
     class EstruturaDowhile
    { 
        public static void Executar() {
            string entrada;

            do
            {
                Console.WriteLine("Olá qual é o seu nome?");
                entrada = Console.ReadLine();
                Console.WriteLine("Seja bem vindo ? {0}", entrada);
                Console.WriteLine("Quer continuar ?");
                entrada = Console.ReadLine();
            } while (entrada.ToLower() == "s"); // importante sempre colocar em " aspas duplas, pois denominase string
           


        }
    }
}
