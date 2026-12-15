using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    public class CarroOpcional
    {
        double desconto = 0.1;

        string nome;
        public string Nome
        {
            get
            {
                return "Opcional " + nome;
            }
            set
            {
                nome = value;
            }
        }

        //Propriedade autoimplementada
        public double Preco { get; set; }

        //Somente leitura
        public double PrecoComDesconto
        {
            get => Preco - (desconto * Preco); //Lambda
        }

        public CarroOpcional()
        {

        }

        public CarroOpcional(string nome,double preco)
        {
            Nome = nome;
            Preco = preco;


        }
        
    }
    class Propriedade
    {
        public static void Executar()
        {

            var P1 = new CarroOpcional("BMW", 300000);
            Console.WriteLine(P1.PrecoComDesconto);

            var p2 = new CarroOpcional();
            p2.Nome = "McLaren";
            p2.Preco = 120000;
            Console.WriteLine(p2.Nome);
            Console.WriteLine(p2.PrecoComDesconto);
        }
    }
}
