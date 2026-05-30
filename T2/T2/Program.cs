using System;
using T2.Funciones;

namespace T2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double totalCompra = 0;
            string productoMasVendido = "";
            string productoMasCaro = "";

            int mayorCantidad = 0;
            double mayorPrecio = 0;

            string continuar;

            do
            {
                Console.Write("Nombre del producto: ");
                string nombre = Console.ReadLine();

                Console.Write("Cantidad: ");
                int cantidad = int.Parse(Console.ReadLine());

                Console.Write("Precio unitario: ");
                double precio = double.Parse(Console.ReadLine());

                totalCompra += cantidad * precio;

                if (cantidad > mayorCantidad)
                {
                    mayorCantidad = cantidad;
                    productoMasVendido = nombre;
                }

                if (precio > mayorPrecio)
                {
                    mayorPrecio = precio;
                    productoMasCaro = nombre;
                }

                Console.Write("¿Desea continuar? (S/N): ");
                continuar = Console.ReadLine().ToUpper();

            } while (continuar == "S");

            double descuento = Class1.CalcularDescuento(totalCompra);
            double totalFinal = totalCompra - descuento;
            double dolares = Class1.ConvertirADolares(totalFinal);

            Console.WriteLine("\n===== RESUMEN =====");
            Console.WriteLine($"Total antes del descuento: S/ {totalCompra:F2}");
            Console.WriteLine($"Descuento: S/ {descuento:F2}");
            Console.WriteLine($"Total final: S/ {totalFinal:F2}");
            Console.WriteLine($"Total en dólares: $ {dolares:F2}");
            Console.WriteLine($"Producto más vendido: {productoMasVendido}");
            Console.WriteLine($"Producto más caro: {productoMasCaro}");

            Console.ReadKey();
        }

    }
}

