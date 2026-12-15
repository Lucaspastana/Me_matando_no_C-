using System;
using System.Collections.Generic; // esse import é necessario
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Colecoes
{

    class ColecoesSet
    {
            public static void Executar()
            {

                var livro = new Produto("A cabana", 20);
                var carrinho = new HashSet<Produto>(); 

                carrinho.Add(livro); 

                var combo = new List<Produto>
            {
                new Produto("Harry Poter",49.9),
                new Produto("Batman",59.9),
                new Produto("Mundo de Oz",69.9),
                
            };

                carrinho.UnionWith(combo); // equivalente a um Add()
                Console.WriteLine(carrinho.Count);

               // carrinho.RemoveAt(2);
                Console.WriteLine(carrinho.Count);

                foreach (var item in carrinho)
                {
                    //Console.Write(carrinho.IndexOf(item));
                    Console.WriteLine($"{item.Nome} {item.Preco}");

                }
        }
    }
}
