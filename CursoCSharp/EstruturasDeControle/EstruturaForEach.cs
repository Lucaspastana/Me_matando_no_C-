using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturasDeControle
{
    class EstruturaForEach
    {
        public static void Executar()
        {
            var phrase = "Ola!";

            foreach(var letter in phrase)
            {
                Console.WriteLine(letter);
            }

            var alunos = new String[] { "Ana", "Lucas", "Nihau" };

            foreach(var aluno in alunos)
            {
                Console.WriteLine(aluno);
            }
        }
    }
}
