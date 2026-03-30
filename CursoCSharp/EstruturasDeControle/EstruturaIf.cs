using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturasDeControle
{
     class EstruturaIf
    {
        public static void Executar()
        {
            bool BomComportamento = false;
            string entrada;

            Console.WriteLine("Digite a nota");
            entrada = Console.ReadLine();
            Double.TryParse(entrada, out double nota);

            //double.TryParse em C# é um método seguro para converter strings em números de ponto flutuante (), retornando um booleano ()
            //que indica sucesso ou falha sem lançar exceções. Ele utiliza a palavra-chave out para atribuir o resultado convertido a uma variável,
            //sendo ideal para entradas de usuário.

            Console.WriteLine("Possui um comportamento (S/N):");
            entrada = Console.ReadLine();

            BomComportamento = entrada == "s" || entrada == "S";

            //if (entrada == "S" || entrada == "s")
            //    BomComportamento = true;
            if(nota >=9.0 && BomComportamento == true)
            {
                Console.WriteLine("Quadro de honra");
            }

        }

    }
}

//Ctrl + K + C  = COMENTAA

/*TryParse is a special bit of magic that tries to convert a string into a specific data type. 
 * Instead of throwing an error when you hand it a strange input (like trying to convert “banana” into a number), 
 * it simply says, “Hey, I couldn’t do that!”, providing a false Boolean result and leaving you unharmed. 
 * Great, isn’t it?
 * 
 ex: 

int result;
bool success = int.TryParse("123", out result);  // success = True, result = 123
success = int.TryParse("banana", out result);    // success = False, result = 0   */

