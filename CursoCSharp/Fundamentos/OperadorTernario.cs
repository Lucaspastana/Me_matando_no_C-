using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos
{
    internal class OperadorTernario
    {
        public static void Executar()
        {
            var note = 7.0;
            var resultado = note >= 7.0 ? "Aprovado" : "LIxooo";

            Console.WriteLine(resultado);

        }
    }
}
