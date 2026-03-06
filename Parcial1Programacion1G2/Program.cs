using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial1Programacion1G2
{
    public class Vehiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Anio { get; set; }

        public Vehiculo(string marca, string modelo, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine("Vehículo:");
            Console.WriteLine("Marca: " + Marca);
            Console.WriteLine("Modelo: " + Modelo);
            Console.WriteLine("Año: " + Anio);
        }

        public virtual void Encender()
        {
            Console.WriteLine("El vehículo se está encendiendo...");
        }
    }


        internal class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("==================================================");
                Console.WriteLine("   SISTEMA DE GESTIÓN DE VEHÍCULOS - PARCIAL I");
                Console.WriteLine("==================================================\n");

                // 1. Crear la lista de tipo base (Vehiculo)
                List<Vehiculo> inventario = new List<Vehiculo>();

                // 2. Agregar 5 Carros (Marca, Modelo, Año, Puertas)
                inventario.Add(new Carro("Toyota", "Hilux", 2024, 4));
                inventario.Add(new Carro("Honda", "Civic", 2023, 4));
                inventario.Add(new Carro("Ford", "Mustang", 2022, 2));
                inventario.Add(new Carro("Nissan", "Sentra", 2021, 4));
                inventario.Add(new Carro("Tesla", "Model 3", 2024, 4));

                // 3. Agregar 5 Motos (Marca, Modelo, Año, Cilindraje)
                inventario.Add(new Moto("Yamaha", "MT-07", 2023, 689));
                inventario.Add(new Moto("Kawasaki", "Ninja 400", 2022, 399));
                inventario.Add(new Moto("Suzuki", "Gixxer 250", 2024, 249));
                inventario.Add(new Moto("BMW", "R 1250 GS", 2023, 1254));
                inventario.Add(new Moto("Honda", "CB500X", 2021, 471));

                // 4. Recorrer la lista usando foreach (Polimorfismo)
                foreach (var v in inventario)
                {
                    v.MostrarInformacion();
                    v.Encender();
                    Console.WriteLine("--------------------------------------------------");
                }

                Console.WriteLine("\nProceso finalizado con éxito.");
                Console.WriteLine("Presione cualquier tecla para salir...");
                Console.ReadKey();
            }
        }
    }