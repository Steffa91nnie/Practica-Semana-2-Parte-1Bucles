using System;
using System.Collections.Generic;

namespace Parte1Bucles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            // FOR PARA CONTAR HASTA 50
            Console.WriteLine("CICLO FOR");

            for (int i = 1; i <= 50; i++)
            {
                if (i == 25)
                    break; // Detener en 25

                if (i % 5 == 0)
                    continue; // Saltar múltiplos de 5

                Console.WriteLine(i);
            }



            // FOREACH PARA SALUDAR ESTUDIANTES EXCEPTO ANA 

            Console.WriteLine("CICLO FOREACH");

            List<string> estudiantes = new List<string>
            {
                "Ana",
                "Adrian",
                "María",
                "Alex"
            };

            foreach (string nombre in estudiantes)
            {
                if (nombre == "Ana")
                    continue; // No saludar a Ana

                Console.WriteLine("Hola " + nombre);
            }


            // WHILE para validar números positivos
            Console.WriteLine("CICLO WHILE");

            while (true)
            {
                Console.Write("Ingrese un número positivo (0 para salir): ");
                string? entrada = Console.ReadLine();

                if (int.TryParse(entrada, out int numero))
                {
                    if (numero == 0)
                        break; // Termina el ciclo

                    if (numero > 100)
                    {
                        Console.WriteLine("Número mayor a 100. Programa terminado.");
                        break;
                    }

                    if (numero > 0)
                        Console.WriteLine("Número válido: " + numero);
                    else
                        Console.WriteLine("Debe ser un número positivo.");
                }
                else
                {
                    Console.WriteLine("Entrada inválida.");
                }
            }



            // DO WHILE (MENÚ) para mostrar números pares o impares del 1 al 20 
            Console.WriteLine("MENÚ DO WHILE");

            int opcion;

            do
            {
                Console.WriteLine("\n1. Mostrar números pares");
                Console.WriteLine("2. Mostrar números impares");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                string? opcionTexto = Console.ReadLine();

                if (!int.TryParse(opcionTexto, out opcion))
                {
                    Console.WriteLine("Opción inválida.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Números pares del 1 al 20:");
                        for (int i = 1; i <= 20; i++)
                        {
                            if (i % 2 == 0)
                                Console.WriteLine(i);
                        }
                        break;

                    case 2:
                        Console.WriteLine("Números impares del 1 al 20:");
                        for (int i = 1; i <= 20; i++)
                        {
                            if (i % 2 != 0)
                                Console.WriteLine(i);
                        }
                        break;

                    case 3:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

            } while (opcion != 3);
        }
    }
}