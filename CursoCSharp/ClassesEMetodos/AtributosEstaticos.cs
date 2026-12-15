using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    public class Produto
    {
        public string Nome;
        public double Preco;
        public  static double Desconto = 0.1;
        // O atributo static está voltado para atributo da classe em si
        // caso queira acessar essa variavel será necessario chamar Produto.Desconto

        public Produto(string nome, double preco,double desconto)
        {
            Nome = nome;
            Preco = preco;
            Desconto = desconto;
        }

        public Produto()
        {

        }

        public double CalcularProduto()
        {
            return Preco - Preco * Desconto;
        }
    }
 
    internal class AtributosEstaticos
    {
        public static void Executar()
        {
            var produto1 = new Produto("caneta", 4.0, 0.5);
            var produto2 = new Produto()
            {
                Nome = "Borracha",
                Preco = 5.3,
               
            };
            Produto.Desconto = 0.5;

            Console.WriteLine("Preço com desconto {0}", produto1.CalcularProduto());
            Console.WriteLine("Preço com desconto {0}", produto2.CalcularProduto());

            //Aqui irei alterar a variavel para todos os produtos
            Produto.Desconto = 0.2;

            Console.WriteLine("Preço com desconto {0}", produto1.CalcularProduto());
            Console.WriteLine("Preço com desconto {0}", produto2.CalcularProduto());




        }

    }
}
