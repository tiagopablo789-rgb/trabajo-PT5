using System;

namespace PromocionesComercio
{
    class Program
    {
        // 1. Bloque principal donde hablamos con el usuario (la cajera en este caso)
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE COBRO CON DESCUENTOS ===");

            // Pedimos el monto total de la compra
            Console.Write("Ingresá el monto total de la compra: $");
            string entradaMonto = Console.ReadLine().Replace('.', ',');
            double montoCompra = double.Parse(entradaMonto);

            // Pedimos el día de la semana
            Console.Write("Ingresá el día de la semana: ");
            string diaSemana = Console.ReadLine();

            // 2. LLAMAMOS A LA FUNCIÓN
            // Le enviamos el monto y el día, y guardamos lo que nos devuelve en la variable 'montoFinal'
            double montoFinal = CalcularMontoConDescuento(montoCompra, diaSemana);

            // Mostramos el resultado
            Console.WriteLine("\n=== TICKET FINAL ===");
            Console.WriteLine("Monto original: $" + montoCompra);

            // Un pequeño cálculo solo para mostrarle a la cajera cuánto fue el descuento en pesos
            double plataDescontada = montoCompra - montoFinal;
            if (plataDescontada > 0)
            {
                Console.WriteLine("Descuento aplicado: -$" + plataDescontada);
            }
            else
            {
                Console.WriteLine("Descuento aplicado: Ninguno");
            }

            Console.WriteLine("-------------------------");
            Console.WriteLine("TOTAL A COBRAR: $" + montoFinal);
            Console.WriteLine("=========================\n");

            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }

        // -------------------------------------------------------------
        // 3. ACÁ CREAMOS LA FUNCIÓN
        // Devuelve un 'double' (el monto a pagar) y recibe dos parámetros: el monto y el día.
        // -------------------------------------------------------------
        static double CalcularMontoConDescuento(double monto, string dia)
        {
            // Pasamos el día a minúsculas y le sacamos los espacios para evitar errores de tipeo
            string diaLimpio = dia.ToLower().Trim();

            double descuento = 0; // Arrancamos asumiendo que no hay descuento

            // Regla 1: Lunes, martes y miércoles (mayor a $150.000 -> 30%)
            if (diaLimpio == "lunes" || diaLimpio == "martes" || diaLimpio == "miércoles" || diaLimpio == "miercoles")
            {
                if (monto > 150000)
                {
                    descuento = monto * 0.30;
                }
            }
            // Regla 2: Jueves y viernes (mayor a $200.000 -> 15%)
            else if (diaLimpio == "jueves" || diaLimpio == "viernes")
            {
                if (monto > 200000)
                {
                    descuento = monto * 0.15;
                }
            }
            // Regla 3: Sábados y domingos (10% sin importar el monto)
            else if (diaLimpio == "sábado" || diaLimpio == "sabado" || diaLimpio == "domingo")
            {
                descuento = monto * 0.10;
            }

            // Calculamos el precio final restándole el descuento al monto original
            double montoFinalAbonar = monto - descuento;

            // Devolvemos el resultado al Main
            return montoFinalAbonar;
        }
    }
}