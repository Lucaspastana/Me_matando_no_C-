using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    internal class Membro
    {
        public static void Executar()
        {
            Pessoa sicrano = new Pessoa();
            sicrano.Nome = "Lucas";
            sicrano.Idade = 20;

            //Console.WriteLine($"{sicrano.Nome} tem {sicrano.Idade} anos");

            sicrano.MostrarApresentacao();

            var fulano = new Pessoa();

            fulano.Nome = "beto";
            fulano.Idade= 50;

            var apresentaralguem = fulano.Apresentar();


        }
    }
}
