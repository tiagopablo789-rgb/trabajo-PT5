using System;

namespace ValidacionRegistro
{
    class Program
    {
        // 1. EL BLOQUE PRINCIPAL
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE REGISTRO ===");

            bool datosValidos = false; // Esta variable nos mantiene en el bucle

            // El bucle se repite mientras los datos NO sean válidos
            while (datosValidos == false)
            {
                Console.Write("\nIngresá un Nombre de Usuario: ");
                string usuario = Console.ReadLine();

                Console.Write("Ingresá una Contraseña: ");
                string contrasena = Console.ReadLine();

                // 2. LLAMAMOS A LAS FUNCIONES
                // Le pasamos los textos a nuestras funciones y guardamos el resultado (true o false)
                bool usuarioOk = ValidarUsuario(usuario);
                bool contrasenaOk = ValidarContrasena(contrasena);

                // 3. EVALUAMOS LOS RESULTADOS
                if (usuarioOk == true && contrasenaOk == true)
                {
                    Console.WriteLine("\n¡Registro exitoso! Bienvenido/a al sistema.");
                    datosValidos = true; // Cambiamos a true para que el bucle while termine
                }
                else
                {
                    Console.WriteLine("\nErrores encontrados:");

                    // Si el usuario falló, mostramos por qué
                    if (usuarioOk == false)
                    {
                        Console.WriteLine("- El usuario solo puede contener letras (sin números, espacios ni símbolos).");
                    }

                    // Si la contraseña falló, mostramos por qué
                    if (contrasenaOk == false)
                    {
                        Console.WriteLine("- La contraseña debe tener al menos: 1 mayúscula, 1 minúscula, 1 número y 1 carácter especial (@, #, etc).");
                    }

                    Console.WriteLine("Por favor, intentá de nuevo.");
                    Console.WriteLine("--------------------------------------------------");
                }
            }

            Console.WriteLine("\nPresioná cualquier tecla para salir...");
            Console.ReadKey();
        }

        // -------------------------------------------------------------
        // FUNCIÓN 1: VALIDADOR DE USUARIO
        // -------------------------------------------------------------
        static bool ValidarUsuario(string nombreUsuario)
        {
            // Si el usuario no escribió nada, devolvemos falso
            if (nombreUsuario == "")
            {
                return false;
            }

            // Revisamos letra por letra
            foreach (char letra in nombreUsuario)
            {
                // char.IsLetter verifica si es una letra. Si NO lo es (ej: puso un número o un espacio), frena todo y devuelve falso.
                if (char.IsLetter(letra) == false)
                {
                    return false;
                }
            }

            // Si el bucle terminó de revisar todas las letras y no encontró errores, entonces está todo bien
            return true;
        }

        // -------------------------------------------------------------
        // FUNCIÓN 2: VALIDADOR DE CONTRASEÑA
        // -------------------------------------------------------------
        static bool ValidarContrasena(string clave)
        {
            // Preparamos nuestras "banderas" en falso
            bool tieneMayuscula = false;
            bool tieneMinuscula = false;
            bool tieneNumero = false;
            bool tieneEspecial = false;

            // Revisamos carácter por carácter
            foreach (char caracter in clave)
            {
                if (char.IsUpper(caracter))
                {
                    tieneMayuscula = true;
                }
                else if (char.IsLower(caracter))
                {
                    tieneMinuscula = true;
                }
                else if (char.IsDigit(caracter))
                {
                    tieneNumero = true;
                }
                // Si no es ni letra ni número (y tampoco un espacio vacío), asumimos que es un carácter especial como @ o #
                else if (char.IsLetterOrDigit(caracter) == false && char.IsWhiteSpace(caracter) == false)
                {
                    tieneEspecial = true;
                }
            }

            // Si logró conseguir las 4 cosas, la contraseña es válida
            if (tieneMayuscula == true && tieneMinuscula == true && tieneNumero == true && tieneEspecial == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}