using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp
{
    internal class ColecoesDictionary
    {
        public static void Executar()
        {
            var filmes = new Dictionary<int, string>();
            filmes.Add(2000, "Gladiador");
            filmes.Add(2002, "Homem-aranha");
            filmes.Add(2004, "Os incriveis");
            filmes.Add(2006, "O grande truque");

            if (filmes.ContainsKey(2004))
            {
                Console.WriteLine("2004" + filmes[2004]);
            }

        }
    }
}
