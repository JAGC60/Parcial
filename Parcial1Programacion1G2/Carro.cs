using System;

namespace Parcial1Programacion1G2
{
    // Aplicando Herencia de Vehiculo
    public class Carro : Vehiculo
    {
        public int NumeroPuertas { get; set; }

        // Constructor: Recibe 4 datos y le pasa 3 a la clase base (Vehiculo)
        public Carro(string marca, string modelo, int anio, int puertas) : base(marca, modelo, anio)
        {
            NumeroPuertas = puertas;
        }

        // Sobrescritura de métodos (Polimorfismo)
        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Tipo: Automóvil | Puertas: {NumeroPuertas}");
        }

        public override void Encender()
        {
            Console.WriteLine($"[SISTEMA]: El carro {Marca} {Modelo} ha encendido el motor de inyección.");
        }
    }
}