using System;
using System.Collections.Generic; // esse import é necessario
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Colecoes
{

    public class Produto
    {
        public string Nome;
        public double Preco;

        public Produto(string nome, double preco)
        {
            Nome = nome;
            Preco = preco;
        }

        public override bool Equals(object obj) // verifica se de fato é um produto
        {
            return obj is Produto produto &&
                   Nome == produto.Nome &&
                   Preco == produto.Preco;
        }

        public override int GetHashCode() // ajuda para a comparação de valores e nao por endereço de memória


        {
            int hashCode = -347481536;
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Nome);
            hashCode = hashCode * -1521134295 + Preco.GetHashCode();
            return hashCode;
        }
    }  
    internal class ColecoesList
    {
        public static void Executar()
        {

            var livro = new Produto("A cabana", 20);
            var carrinho = new List<Produto>(); // notação do generics

            carrinho.Add(livro); //.Add(): Adiciona um único elemento ao final da lista ou coleção por vez.

            var combo = new List<Produto>
            {
                new Produto("Harry Poter",49.9),
                new Produto("Batman",59.9),
                new Produto("Mundo de Oz",69.9),
            };

            carrinho.AddRange(combo); //.AddRange(): Adiciona vários elementos (uma coleção, lista ou array) de uma só vez ao final da coleção.
            Console.WriteLine(carrinho.Count);

            carrinho.RemoveAt(2);
            Console.WriteLine(carrinho.Count);

            foreach(var item in carrinho)
            {
                Console.Write(carrinho.IndexOf(item));
                Console.WriteLine($"{item.Nome} {item.Preco}");

            }


        }
    }
}
