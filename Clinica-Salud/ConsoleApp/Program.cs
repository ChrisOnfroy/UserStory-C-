using System;

using ConsoleApp.Models;
using ConsoleApp.Services;

class Program
{
    static void Main(string[] args)
    {
        List<Paciente> pacientes = new List<Paciente>();

        PacienteService pacienteService = new PacienteService();
        
        int opcion = 0;

        while (opcion != 4)
        {
            Console.Clear();

            Console.WriteLine("=================================");
            Console.WriteLine("      CLÍNICA SALUD+");
            Console.WriteLine("=================================");
            Console.WriteLine("1. Registrar paciente");
            Console.WriteLine("2. Listar pacientes");
            Console.WriteLine("3. Buscar paciente");
            Console.WriteLine("4. Salir");
            Console.WriteLine("=================================");
            Console.Write("Seleccione una opción: ");

            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out opcion))
            {
                switch (opcion)
                {
                    case 1:
                        pacienteService.RegistrarPaciente(pacientes);
                        break;

                    case 2:
                        pacienteService.ListarPacientes(pacientes);
                        break;

                    case 3:
                        Console.Write("Ingrese el nombre del paciente: ");
                        string nombre = Console.ReadLine();

                        pacienteService.BuscarPacientePorNombre(pacientes, nombre);
                        break;

                    case 4:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Por favor, ingrese un número válido.");
            }

            if (opcion != 4)
            {
                Console.WriteLine("\nPresione ENTER para continuar...");
                Console.ReadLine();
            }
        }
    }
}