using ConsoleApp.Models;
using ConsoleApp.Services;

class Program
{
    static void Main(string[] args)
    {
        PacienteService pacienteService = new PacienteService();
        List<Paciente> pacientes = pacienteService.CrearPacientesDeEjemplo();

        int opcion = 0;

        while (opcion != 9)
        {
            Console.Clear();

            Console.WriteLine("=================================");
            Console.WriteLine("      CLINICA VETERINARIA");
            Console.WriteLine("=================================");
            Console.WriteLine("1. Registrar paciente");
            Console.WriteLine("2. Listar pacientes");
            Console.WriteLine("3. Buscar paciente por nombre");
            Console.WriteLine("4. Buscar paciente por ID");
            Console.WriteLine("5. Modificar paciente");
            Console.WriteLine("6. Eliminar paciente");
            Console.WriteLine("7. Ver consultas LINQ");
            Console.WriteLine("8. Ver demo POO");
            Console.WriteLine("9. Salir");
            Console.WriteLine("=================================");
            Console.Write("Seleccione una opcion: ");

            string? entrada = Console.ReadLine();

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
                        string nombre = Console.ReadLine() ?? string.Empty;

                        pacienteService.BuscarPacientePorNombre(pacientes, nombre);
                        break;

                    case 4:
                        Dictionary<int, Paciente> pacientesPorId = pacienteService.CrearDiccionarioPorId(pacientes);
                        pacienteService.BuscarPacientePorId(pacientesPorId);
                        break;

                    case 5:
                        pacienteService.ModificarPaciente(pacientes);
                        break;

                    case 6:
                        pacienteService.EliminarPaciente(pacientes);
                        break;

                    case 7:
                        pacienteService.MostrarConsultasLinq(pacientes);
                        break;

                    case 8:
                        pacienteService.MostrarDemoPoo();
                        break;

                    case 9:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Por favor, ingrese un numero valido.");
            }

            if (opcion != 9)
            {
                Console.WriteLine("\nPresione ENTER para continuar...");
                Console.ReadLine();
            }
        }
    }
}

3.