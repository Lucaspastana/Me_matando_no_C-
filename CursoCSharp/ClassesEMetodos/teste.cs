using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{

    class animal
    {
        int comer;
        // bool dormir;


        public int Comer(int a)
        {
            comer += ++a;
            return comer;

        }
        public bool Dormir(bool b)
        {
            b = true ;
            return b;

        }


    }
    class teste
    {
        public static void Executar()
        {
            var p1 = new animal();
            //var q1 = p1.Comer(10);
           // Console.WriteLine(q1);
            Console.WriteLine($"{p1.Comer(4)} Comeu está tranquilo ! {p1.Dormir(false)}");
           
        }

    }
}
