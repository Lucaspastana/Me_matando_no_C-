using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    public class Cliente
    {
        public string Nome;
        DateTime Nascimento;

        public Cliente(string nome, DateTime nascimento)
        {
            Nome = nome;
            Nascimento = nascimento;
        }

        public String GetNascimento()
        {
            return String.Format("{0}/{1}/{2}", Nascimento.Day, Nascimento.Month, Nascimento.Year);
        }
    }



    class ReadOnly
    {
        static public void Executar()
        {

            var Cliente1 = new Cliente("Lucas",new DateTime( 2005,08,10));

            Console.WriteLine(Cliente1.Nome);
            Console.WriteLine(Cliente1.GetNascimento());

        }
    }
}
