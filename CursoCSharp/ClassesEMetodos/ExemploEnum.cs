using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    public enum Genero { Acao, Aventura, Terro, Animacao, Comedia }

    public class Filme
    {
        public string Titulo;
        public Genero GeneroDoFilme;
    }

    class ExemploEnum
    {

        public static void Executar()
        {

            // int id = (int)Genero.Acao;
            var p1 = new Filme();
            p1.Titulo = "Six_Seven";
            p1.GeneroDoFilme = Genero.Comedia;

            Genero s1 = Genero.Comedia;


            Console.WriteLine(s1);

            Console.WriteLine("{0} é {1}!", p1.Titulo, p1.GeneroDoFilme);

        }
    }
}
