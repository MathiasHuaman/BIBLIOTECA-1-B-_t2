using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIBLIOTECA1_B
{
    public class Class2
    {
        public static bool Equipajes_Encomienda()
        {
            string tipo_equipaje;
            double ancho, largo, alto, peso, volumen = 0;
            bool tipo_valido = false, config = false;

            Console.WriteLine("-----------------------------------------");
            Console.WriteLine("        EQUIPAJES Y ENCOMIENDAS         ");
            Console.WriteLine("-----------------------------------------");
            tipo_equipaje = Console.ReadLine().ToUpper();



            do
            {
                Console.WriteLine("Ingrese tipo de equipaje (Maleta, Caja o Bulto): ");
                tipo_equipaje = Console.ReadLine().ToUpper();
                if (tipo_equipaje != "MALETA" && tipo_equipaje != "CAJA" && tipo_equipaje != "BULTO")
                {
                    tipo_valido = true;


                }
                else
                {
                    Console.WriteLine("Tipo no válido. Ingrese nuevamente (Maleta, Caja o Bulto).");
                }
            } while (!tipo_valido);

            Console.Write("Ancho del equipaje (m): ");
            ancho = double.Parse(Console.ReadLine());
            Console.Write("Largo del equipaje (m):");
            largo = double.Parse(Console.ReadLine());
            Console.Write("Alto del equipaje (m): ");
            alto = double.Parse(Console.ReadLine());
            Console.Write("Peso del equipaje (kg): ");
            peso = double.Parse(Console.ReadLine());

            volumen = ancho * largo * alto;



            if (volumen <= 0.3 && peso <= 25)
            {
                config = true;
            }
            else
            {
                config = false;
            }
            return config;




        }
    }
}
