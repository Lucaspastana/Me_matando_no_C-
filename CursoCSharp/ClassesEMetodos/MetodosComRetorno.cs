using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    class CalculadoraComum
    {
        // Todo método dentro de uma classe tem que ter uma assinatura unica,
       // e assinatura unica tem haver com nome e os parametros.
        public int Somar(double a, int b)
        {
            return (int) a + b; // Esse (int) é a conversão para int
        }
        public int Subtrair(int a, int b)
        {
            return a - b;
        }
        public int Multiplicar(int a, int b)
        {
            return a * b;
        }
    }

    class CalculadoraCadeia
    {
        int memoria;

        public CalculadoraCadeia Somar(int a)
        {
            memoria += a;
            return this;
        }
        public CalculadoraCadeia Multiplicar(int a)
        {
            memoria *= a;
            return this;
        }
        public CalculadoraCadeia Limpar()
        {
            memoria = 0;
            return this;
        }

        public CalculadoraCadeia Imprimir()
        {
            Console.WriteLine(memoria);
            return this;
        }

        public int Resultado()
        {
            return memoria;
        }
    }


    class MetodosComRetorno
    {
        public static void Executar()
        {
            var calculadoracomum = new CalculadoraComum();
            var resultado = calculadoracomum.Somar(5, 5);
            Console.WriteLine($"{calculadoracomum.Subtrair(5,5)}{calculadoracomum.Somar(5, 5)}");

            var calculadoraCadeia = new CalculadoraCadeia();
            calculadoraCadeia.Somar(9).Multiplicar(9).Limpar().Imprimir(); // interessante esse tipo de chamada
            resultado = calculadoraCadeia.Somar(5).Multiplicar(2).Resultado();
            Console.WriteLine(resultado);
            


        }
    }
}
