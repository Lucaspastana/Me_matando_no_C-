using System;
using System.Collections.Generic; // estou usando isso para a queue <string>
using System.Collections; // apenas para a fila

namespace CursoCSharp.Colecoes
{
    internal class ColecoesQueue
    {

        public static void Executar()
        {
            var fila = new Queue<string>(); //aceita apenas string, essa fila.
            fila.Enqueue("Loureiro"); //para adicionar na fila
            fila.Enqueue("Asato"); 
            fila.Enqueue("Johnson");

            Console.WriteLine(fila.Peek()); //pega apenas o primeiro elemento da fila
            Console.WriteLine(fila.Count); // usa o Count para as coleções 

            Console.WriteLine(fila.Dequeue()); //tira a primeira pessoa da fila
            Console.WriteLine(fila.Count);

            foreach(var p1 in fila)
            {
                Console.WriteLine(p1);
            }

            var salada = new Queue();
            salada.Enqueue("Texto");
            salada.Enqueue(true);
            salada.Enqueue(3);
            salada.Enqueue(1.38);

            Console.WriteLine(salada.Contains("item")); // esse contains é para validar se tem na lista 
            Console.WriteLine(salada.Contains(1.38)); // esse contains é para validar se tem na lista 
        }
    }
}
