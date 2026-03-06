using System;

namespace Parcial1Programacion1G2
{
    public class Moto : Vehiculo
    {
        public int Cilindraje { get; set; }

        // Constructor: Pasa marca, modelo y anio al padre
        public Moto(string marca, string modelo, int anio, int cilindraje) : base(marca, modelo, anio)
        {
            Cilindraje = cilindraje;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Tipo: Motocicleta | Cilindraje: {Cilindraje}cc");
        }

        public override void Encender()
        {
            Console.WriteLine($"[SISTEMA]: La moto {Marca} {Modelo} ha encendido por botón eléctrico.");
        }
    }
}