using System;

class ObraArte
{
    public string Nombre;
    public double PrecioBase;
}

class Postor
{
    public string Nombre;
    public double PresupuestoMaximo;
}

class Program
{
    static void Main()
    {
        ObraArte obra = new ObraArte();
        obra.Nombre = "Cuadro";
        obra.PrecioBase = 100;

        double ultimaOferta = obra.PrecioBase;
        bool seguir = true;

        Console.WriteLine("Subasta iniciada: " + obra.Nombre);
        Console.WriteLine("Precio base: " + obra.PrecioBase);

        while (seguir)
        {
            Console.WriteLine("\nNombre del postor (o VENDIDO):");
            string nombre = Console.ReadLine();

            if (nombre == "VENDIDO")
            {
                seguir = false;
                break;
            }

            Console.WriteLine("Presupuesto:");
            double presupuesto = Convert.ToDouble(Console.ReadLine());

            Postor p = new Postor();
            p.Nombre = nombre;
            p.PresupuestoMaximo = presupuesto;

            Console.WriteLine("Oferta:");
            double oferta = Convert.ToDouble(Console.ReadLine());

            if (oferta < ultimaOferta * 1.10)
            {
                Console.WriteLine("Muy baja, rechazada");
                continue;
            }

            if (oferta > p.PresupuestoMaximo)
            {
                Console.WriteLine("No alcanza el presupuesto");
                continue;
            }

            ultimaOferta = oferta;
            Console.WriteLine("Oferta aceptada");
        }

        double comision = ultimaOferta * 0.10;
        double total = ultimaOferta + comision;

        Console.WriteLine("\nSUBASTA TERMINADA");
        Console.WriteLine("Final: " + ultimaOferta);
        Console.WriteLine("Comisión: " + comision);
        Console.WriteLine("Total: " + total);
    }
}