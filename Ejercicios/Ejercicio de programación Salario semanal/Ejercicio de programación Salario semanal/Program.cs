using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_de_programación_Salario_semanal
{
    internal class Program
    {
        static double costoHorasTrabajadas;
        static double cantidadHorasTrabajadas;
        static double totalDevengado;
        static void Main(string[] args)
        {
            Console.WriteLine(".....Calcular el Salario Semanal.....");
            LeerDatos();
            CalcularSalario();
            MostrarResultados();


            Console.ReadKey();
        }

        
        static void LeerDatos()
        {
            Console.Write("El Costo por hora: L ");
            costoHorasTrabajadas = Convert.ToDouble(Console.ReadLine());

            Console.Write("las Horas trabajadas: ");
            cantidadHorasTrabajadas = Convert.ToDouble(Console.ReadLine());
        }

        
        static void CalcularSalario()
        {
            totalDevengado = costoHorasTrabajadas * cantidadHorasTrabajadas;
        }

       
        static void MostrarResultados()
        {
            Console.WriteLine($"\nCosto por hora: L {costoHorasTrabajadas:N2}");
            Console.WriteLine($"Horas trabajadas: {cantidadHorasTrabajadas:N2}");
            Console.WriteLine($"Total devengado: L {totalDevengado:N2}");


        }
    }
}
