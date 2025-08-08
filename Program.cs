using System;

namespace EjerciciosForeach
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ejercicio 1: Lista de estudiantes");
            ImprimirListaEstudiantes();

            Console.WriteLine("\nEjercicio 2: Suma de números");
            CalcularSumaNumeros();

            Console.WriteLine("\nEjercicio 3: Productos y precios");
            MostrarProductosYPrecios();
        }

        static void ImprimirListaEstudiantes()
        {
            string[] estudiantes = { "Ana", "Luis", "Carlos", "María", "Jorge" };

            foreach (string nombre in estudiantes)
            {
                Console.WriteLine($"- {nombre}");
            }
        }

        static void CalcularSumaNumeros()
        {
            int[] numeros = { 5, 10, 15, 20, 25 };
            int suma = 0;

            foreach (int numero in numeros)
            {
                suma += numero;
            }

            Console.WriteLine($"La suma total es: {suma}");
        }

        static void MostrarProductosYPrecios()
        {
            string[] productos = { "Laptop", "Mouse", "Teclado", "Monitor" };
            double[] precios = { 1200.50, 25.99, 45.00, 220.75 };

            for (int i = 0; i < productos.Length; i++)
            {
                Console.WriteLine($"{productos[i]} - ${precios[i]:F2}");
            }
        }
    }
}

