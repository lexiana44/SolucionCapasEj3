using System;
using SolucionCapas.Negocio;

namespace SolucionCapas.Presentacion
{
    public class Program
    {
        public static void Main()
        {
            Console.Write("Ingrese la patente del vehículo: ");
            string patente = Console.ReadLine();

            VehiculoNegocio negocio = new VehiculoNegocio();

            Vehiculo vehiculo = negocio.ObtenerVehiculo(patente);

            if (vehiculo != null)
            {
                Console.WriteLine("Vehículo encontrado:");
                Console.WriteLine($"Patente: {vehiculo.Patente}");
                Console.WriteLine($"Modelo: {vehiculo.Modelo}");

                if (vehiculo.TieneDeuda)
                {
                    Console.WriteLine("Tiene deudas pendientes.");
                }
                else
                {
                    Console.WriteLine("No tiene deudas pendientes.");
                }
            }
            else
            {
                Console.WriteLine("Patente inválida o vehículo inexistente.");
            }

            Console.ReadKey();
        }
    }
}