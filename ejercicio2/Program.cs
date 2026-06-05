using System;

namespace AdministracionEscolar
{
    // 1. Definimos el "struct" para el Alumno
    struct Alumno
    {
        public string Nombre;
        public double Nota1;
        public double Nota2;
        public double Nota3;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE ADMINISTRACIÓN ESCOLAR ===");

            // 2. Simulamos la lista creando un Array de 10 espacios del tipo Alumno
            Alumno[] listaAlumnos = new Alumno[10];

            Console.WriteLine("Por favor, ingresá los datos de los 10 alumnos.\n");

            // 3. Usamos un bucle para cargar los 10 alumnos
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("--- Alumno " + (i + 1) + " ---");

                Console.Write("Nombre: ");
                listaAlumnos[i].Nombre = Console.ReadLine();

                // Pedimos las 3 notas (usamos Replace por las dudas con el punto/coma decimal)
                Console.Write("Nota 1: ");
                string ent1 = Console.ReadLine().Replace('.', ',');
                listaAlumnos[i].Nota1 = double.Parse(ent1);

                Console.Write("Nota 2: ");
                string ent2 = Console.ReadLine().Replace('.', ',');
                listaAlumnos[i].Nota2 = double.Parse(ent2);

                Console.Write("Nota 3: ");
                string ent3 = Console.ReadLine().Replace('.', ',');
                listaAlumnos[i].Nota3 = double.Parse(ent3);

                Console.WriteLine(); // Dejamos un renglón en blanco para separar
            }

            Console.Clear(); // Limpiamos la pantalla para que quede el reporte prolijo
            Console.WriteLine("=== REPORTE DE PROMEDIOS ===");

            // 4. ACÁ LLAMAMOS A LA FUNCIÓN y le pasamos nuestra lista (el Array entero)
            MostrarPromedios(listaAlumnos);

            Console.WriteLine("============================");
            Console.WriteLine("\nPresioná cualquier tecla para salir...");
            Console.ReadKey();
        }

        // -------------------------------------------------------------
        // 5. ACÁ CREAMOS LA FUNCIÓN
        // Usamos 'void' porque esta función no "devuelve" un número al Main, 
        // simplemente hace el trabajo de imprimir los datos por pantalla.
        // Entre paréntesis le decimos que va a recibir un Array de tipo Alumno.
        // -------------------------------------------------------------
        static void MostrarPromedios(Alumno[] listaRecibida)
        {
            // La función recibe el Array y lo recorre con su propio bucle
            for (int i = 0; i < listaRecibida.Length; i++)
            {
                // Calculamos el promedio sumando las 3 notas y dividiendo por 3
                // (Usamos paréntesis para que sume primero y divida después)
                double promedio = (listaRecibida[i].Nota1 + listaRecibida[i].Nota2 + listaRecibida[i].Nota3) / 3;

                // Mostramos el nombre y el promedio en pantalla
                Console.WriteLine("Alumno: " + listaRecibida[i].Nombre + " | Promedio: " + promedio);
            }
        }
    }
}