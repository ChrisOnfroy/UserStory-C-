using ConsoleApp.Models;
using ConsoleApp.Services;

class Program
{
    static async Task Main(string[] args)
    {
        PacienteService pacienteService = new PacienteService();
        ClinicaAsyncService clinicaAsyncService = new ClinicaAsyncService();
        List<Paciente> pacientes = pacienteService.CrearPacientesDeEjemplo();

        int opcion = 0;

        while (opcion != 15)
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
            Console.WriteLine("9. Buscar mascota por paciente");
            Console.WriteLine("10. Ver demo excepciones y depuracion");
            Console.WriteLine("11. Ver demo async/await");
            Console.WriteLine("12. Ver demo Task.WhenAll y Task.WhenAny");
            Console.WriteLine("13. Ver demo atencion concurrente");
            Console.WriteLine("14. Ver demo registro paralelo de mascotas");
            Console.WriteLine("15. Salir");
            Console.WriteLine("=================================");
            Console.Write("Seleccione una opcion: ");

            string? entrada = Console.ReadLine();

            if (int.TryParse(entrada, out opcion))
            {
                try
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
                            pacienteService.BuscarMascotaEnPaciente(pacientes);
                            break;

                        case 10:
                            pacienteService.MostrarDemoExcepcionesYDebug();
                            break;

                        case 11:
                            await clinicaAsyncService.MostrarDemoAsyncAwaitAsync();
                            break;

                        case 12:
                            await clinicaAsyncService.MostrarDemoTareasClinicaAsync();
                            break;

                        case 13:
                            await clinicaAsyncService.MostrarDemoAtencionConcurrenteAsync(pacientes);
                            break;

                        case 14:
                            await clinicaAsyncService.MostrarDemoRegistroMascotasAsync();
                            break;

                        case 15:
                            Console.WriteLine("Saliendo del sistema...");
                            break;

                        default:
                            Console.WriteLine("Opcion no valida.");
                            break;
                    }
                }
                catch (Exception exception)
                {
                    ErrorLogger.Registrar(exception, "Error no controlado en el menu principal");
                    Console.WriteLine("El sistema pudo continuar despues de registrar el error.");
                }
            }
            else
            {
                Console.WriteLine("Por favor, ingrese un numero valido.");
            }

            if (opcion != 15)
            {
                Console.WriteLine("\nPresione ENTER para continuar...");
                Console.ReadLine();
            }
        }
    }
}
