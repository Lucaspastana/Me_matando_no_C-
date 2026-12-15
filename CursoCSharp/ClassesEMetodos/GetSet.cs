using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    public class Moto
    {
        private string Marca;
        private string Modelo;
        private int Cilindrada;
        //private uint Cilindrada; sem sinal 

        public Moto(string marca,string modelo,int cilindrada)
        {
            //Marca = marca;
            //Modelo = modelo;
            //Cilindrada = cilindrada;
            SetModelo(modelo); // aqui eu garanto que os parametros passam pelos set (atributos do objeto)
            SetMarca(marca);
            SetCilindrada(cilindrada);
        }

        public Moto()
        {

        }

        public string GetMarca()
        {
            return Marca;
        }

        public void SetMarca(string marca) {

            Marca = marca;
        }
        public string GetModelo()
        {
            return Modelo;
        }
        public void SetModelo(string modelo)
        {

            Modelo = modelo;
        }

        public int GetCilindrada()
        {
            return Cilindrada;
        }

        public void SetCilindrada(int cilindrada)
        {
            Cilindrada = cilindrada;
        }
    }
    class GetSet
    {
        public static void Executar()
        {
            var moto1 = new Moto("Xj", "Yamaha", 800);

            Console.WriteLine(moto1.GetMarca());
            Console.WriteLine(moto1.GetModelo());
            Console.WriteLine(moto1.GetCilindrada());

            var moto2 = new Moto();
            moto2.SetCilindrada(350);
            moto2.SetModelo("Fazer");
            moto2.SetMarca("Yamaha");

            Console.WriteLine(moto2.GetModelo() + " " + moto2.GetMarca());
        }
    }
}
