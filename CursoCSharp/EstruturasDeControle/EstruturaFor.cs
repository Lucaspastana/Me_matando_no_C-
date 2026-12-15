using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturasDeControle
{
    class EstruturaFor
    {
        public static void Executar()
        {
            //for (int i = 0; i <= 10; i++)
            //{
            //    Console.WriteLine($"oii{i}");
            //    i++;
            //}



            double somatorio = 0;
            string entrada;

            Console.WriteLine("Informe o tamanho da turma");
            entrada = Console.ReadLine();
            int.TryParse(entrada, out int tamanhoturma);

            for (int i = 1; i <= tamanhoturma; i++)
            {
                Console.Write("Informe a nota do aluno {0}", i);
                entrada = Console.ReadLine();
                double.TryParse(entrada, out double notaAtual);

                somatorio += notaAtual;
            }

            double media = tamanhoturma > 0 ? somatorio / tamanhoturma : 0;
            Console.WriteLine("Média da turma {0}", media);




        }
    }
}
