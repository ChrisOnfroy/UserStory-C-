using ConsoleApp.Models;

namespace ConsoleApp.Services;

public class PacienteService
{
    public void RegistrarPaciente(List<Paciente> lista)
    {
        Console.WriteLine("\n--- Registrar paciente ---");
        
        string nombre = "";

        while (string.IsNullOrWhiteSpace(nombre) ||
               !nombre.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
        {
            Console.Write("Nombre: ");
            nombre = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
            }
            else if (!nombre.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                Console.WriteLine("El nombre solo puede contener letras y espacios.");
            }
        }

        int edad = 0;
        bool edadValida = false;

        while (!edadValida)
        {
            try
            {
                Console.Write("Edad: ");
                edad = int.Parse(Console.ReadLine());

                if (edad < 0)
                {
                    Console.WriteLine("La edad no puede ser negativa.");
                }
                else
                {
                    edadValida = true;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("La edad debe ser un número entero válido.");
            }
        }
        
        string sintoma = "";

        while (string.IsNullOrWhiteSpace(sintoma) || sintoma.All(char.IsDigit))
        {
            Console.Write("Síntoma: ");
            sintoma = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(sintoma))
            {
                Console.WriteLine("El síntoma no puede estar vacío.");
            }
            else if (sintoma.All(char.IsDigit))
            {
                Console.WriteLine("El síntoma no puede contener solamente números.");
            }
        }

        Paciente paciente = new Paciente
        {
            Id = Guid.NewGuid(),
            Nombre = nombre,
            Edad = edad,
            Sintomas = sintoma
        };

        lista.Add(paciente);

        Console.WriteLine("\nPaciente registrado correctamente.");
    }

    public void ListarPacientes(List<Paciente> lista)
    {
        Console.WriteLine("\n--- Lista de pacientes ---");

        foreach (Paciente paciente in lista)
        {
            Console.WriteLine($"Id: {paciente.Id}");
            Console.WriteLine($"Nombre: {paciente.Nombre}");
            Console.WriteLine($"Edad: {paciente.Edad}");
            Console.WriteLine($"Síntoma: {paciente.Sintomas}");
            Console.WriteLine("-------------------------");
        }
    }

    public void BuscarPacientePorNombre(List<Paciente> lista, string nombre)
    {
        Console.WriteLine("\n--- Buscar paciente ---");

        Paciente pacienteEncontrado = lista.FirstOrDefault(
            p => p.Nombre.ToLower() == nombre.ToLower()
        );

        if (pacienteEncontrado != null)
        {
            Console.WriteLine($"Id: {pacienteEncontrado.Id}");
            Console.WriteLine($"Nombre: {pacienteEncontrado.Nombre}");
            Console.WriteLine($"Edad: {pacienteEncontrado.Edad}");
            Console.WriteLine($"Síntoma: {pacienteEncontrado.Sintomas}");
        }
        else
        {
            Console.WriteLine("Paciente no encontrado.");
        }
    }
}