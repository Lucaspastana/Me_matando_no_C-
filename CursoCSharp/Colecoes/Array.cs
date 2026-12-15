using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Colecoes
{
    internal class Array
    {

        public static void Executar()
        {
            string[] alunos = new string[5];
            alunos[0] = "Lucas";
            alunos[1] = "Bea";
            alunos[2] = "Gabriel";
            alunos[3] = "Otochi";

            foreach(var aluno in alunos)
            {
                Console.WriteLine(aluno);


                
            }

        }
    }
}
