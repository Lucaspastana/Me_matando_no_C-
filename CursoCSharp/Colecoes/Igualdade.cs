using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Colecoes
{
    internal class Igualdade
    {

        public class Produto2
        {
            public string Nome;
            public double Valor;

             public Produto2(string nome, double valor)
            {
                Nome = nome;
                // Valor = Valor;
                Valor = valor;

            }

            public override bool Equals(object obj)
            {
                Produto2 outroProduto = (Produto2)obj;
                bool mesmoNome = Nome == outroProduto.Nome; // Ele tem o mesmo nome
                bool mesmoPreco = Valor == outroProduto.Valor; // Tem o mesmo valor
                return mesmoNome && mesmoPreco;


            }


            public override int GetHashCode()
            {
                return Nome.Length;
            }
        }

        public static void Executar()
        {
            var p1 = new Produto2("Caneta",1.89);
            var p2 = new Produto2("Caneta",1.89);
            var p3 = p2;

            Console.WriteLine(p1 == p2);

            Console.WriteLine(p3 == p2);

        }
    }
}
