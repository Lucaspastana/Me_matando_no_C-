using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    class ValorVsReferencia
    {
        public class Dependente
        {
            public string Nome;
            public int Idade;

        }
        public static void Executar()
        {
            int Numero = 2;
            int copiaNumero = Numero;

            Console.WriteLine($"{Numero}, {copiaNumero}");
            Numero++;
            Console.WriteLine($"{Numero},{copiaNumero}");

            Dependente dep = new Dependente
            {
                Idade = 10,
                Nome = "Lucas"
            };

            Dependente copiaDep = dep;

            Console.WriteLine($"{dep.Nome},{copiaDep.Nome}");
            Console.WriteLine($"{dep.Idade},{copiaDep.Idade}");

            copiaDep.Nome = "Renato";
            copiaDep.Idade = 24;

            Console.WriteLine($"{dep.Nome},{copiaDep.Nome}");
            Console.WriteLine($"{dep.Idade},{copiaDep.Idade}");

            // A diferença de usar o struct é que ele vai retornar os dois valores setados
            // um para o lucas de 10, e outro o renato de 24. se fosse class retornava apenas o renato-
        }
    }
}
