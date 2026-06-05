using System;

namespace SistemaFacturacion
{
    class Program
    {
        // 1. Este es nuestro bloque principal donde interactuamos con el usuario
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE FACTURACIÓN ===");

            // Pedimos el precio de compra. Usamos Replace por el tema de las comas y puntos.
            Console.Write("Ingresá el precio de compra del producto: $");
            string entradaCompra = Console.ReadLine().Replace('.', ',');
            double compra = double.Parse(entradaCompra);

            // Pedimos el porcentaje de ganancia
            Console.Write("Ingresá el margen de ganancia deseado (en %): ");
            string entradaMargen = Console.ReadLine().Replace('.', ',');
            double margen = double.Parse(entradaMargen);

            // 2. ACÁ LLAMAMOS A NUESTRA FUNCIÓN
            // Le "pasamos" los dos datos que necesita, y la función nos "devuelve" el precio final
            double precioFinal = CalcularPrecioVenta(compra, margen);

            // Mostramos el resultado
            Console.WriteLine("\n=== RESULTADO ===");
            Console.WriteLine("El Precio de Venta al Público debe ser: $" + precioFinal);
            Console.WriteLine("=================\n");

            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }

        // -------------------------------------------------------------
        // 3. ACÁ CREAMOS LA FUNCIÓN (Va por fuera del Main, pero adentro de la clase Program)
        // Usamos 'double' antes del nombre porque esta función nos va a devolver un número decimal
        // -------------------------------------------------------------
        static double CalcularPrecioVenta(double precioCompra, double margenGanancia)
        {
            // Calculamos cuánto dinero extra queremos ganar
            double dineroGanancia = precioCompra * (margenGanancia / 100);

            // Se lo sumamos al costo original
            double precioVenta = precioCompra + dineroGanancia;

            // La instrucción 'return' es clave: es lo que la función escupe hacia afuera para que el Main lo use
            return precioVenta;
        }
    }
}