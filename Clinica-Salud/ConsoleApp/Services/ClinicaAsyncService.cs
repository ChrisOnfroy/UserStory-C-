using ConsoleApp.Models;

namespace ConsoleApp.Services;

public class ClinicaAsyncService
{
    public async Task RegistrarPacienteAsync(Paciente paciente)
    {
        Console.WriteLine("\n--- Registro asincrono de paciente ---");
        Console.WriteLine($"Inicio del registro de {paciente.Nombre}.");

        // async/await conviene cuando una operacion tarda y no queremos bloquear el hilo principal.
        await Task.Delay(1500);

        paciente.Registrar();
        Console.WriteLine($"Registro finalizado para {paciente.Nombre}.");
    }

    public async Task MostrarDemoAsyncAwaitAsync()
    {
        Console.WriteLine("\n--- Demo async y await ---");
        Console.WriteLine("Mensaje antes de iniciar una operacion que tarda.");

        Paciente paciente = new Paciente(200, "Valentina Mora", 29, "Calle 50 #7-14", "3021112233", "Revision anual");
        paciente.AgregarMascota(new Mascota("Bruno", 3, "Perro", "Golden"));

        Task registroTask = RegistrarPacienteAsync(paciente);

        Console.WriteLine("La aplicacion puede mostrar este mensaje mientras el registro sigue en curso.");
        await registroTask;

        Console.WriteLine("Mensaje despues de esperar la operacion asincrona.");
    }

    public async Task MostrarDemoTareasClinicaAsync()
    {
        Console.WriteLine("\n--- Demo Task.Run, Task.WhenAll y Task.WhenAny ---");

        Task<string> historialTask = Task.Run(() => SimularProcesoClinico("Cargar historial clinico", 1700));
        Task<string> citaTask = Task.Run(() => SimularProcesoClinico("Agendar cita", 900));
        Task<string> notificacionTask = Task.Run(() => SimularProcesoClinico("Enviar notificacion", 1200));

        Task<string> primeraTarea = await Task.WhenAny(historialTask, citaTask, notificacionTask);
        Console.WriteLine($"Task.WhenAny: primero termino -> {await primeraTarea}");

        string[] resultados = await Task.WhenAll(historialTask, citaTask, notificacionTask);
        Console.WriteLine("Task.WhenAll: todos los procesos finalizaron:");

        foreach (string resultado in resultados)
        {
            Console.WriteLine($"- {resultado}");
        }
    }

    public async Task MostrarDemoAtencionConcurrenteAsync(List<Paciente> pacientes)
    {
        Console.WriteLine("\n--- Demo atencion concurrente de pacientes ---");

        IEnumerable<Task<string>> tareasAtencion = pacientes
            .Take(3)
            .Select(paciente => Task.Run(() => AtenderPaciente(paciente)));

        string[] resultados = await Task.WhenAll(tareasAtencion);

        foreach (string resultado in resultados)
        {
            Console.WriteLine($"- {resultado}");
        }

        Console.WriteLine("Todas las atenciones concurrentes finalizaron.");
    }

    public async Task MostrarDemoRegistroMascotasAsync()
    {
        Console.WriteLine("\n--- Demo registro simultaneo de mascotas ---");

        List<Mascota> mascotas = new List<Mascota>
        {
            new Mascota("Lola", 2, "Perro", "Criollo"),
            new Mascota("Simba", 4, "Gato", "Bengali"),
            new Mascota("Paco", 1, "Ave", "Loro")
        };

        IEnumerable<Task> tareasRegistro = mascotas.Select(RegistrarMascotaAsync);
        await Task.WhenAll(tareasRegistro);

        Console.WriteLine("Todas las mascotas fueron registradas en paralelo.");
    }

    private static string SimularProcesoClinico(string nombreProceso, int milisegundos)
    {
        Thread.Sleep(milisegundos);
        return $"{nombreProceso} completado en {milisegundos} ms";
    }

    private static string AtenderPaciente(Paciente paciente)
    {
        int duracion = 700 + paciente.Edad * 10;
        Thread.Sleep(duracion);
        return $"{paciente.Nombre} atendido en {duracion} ms";
    }

    private static async Task RegistrarMascotaAsync(Mascota mascota)
    {
        Console.WriteLine($"Iniciando registro de {mascota.Nombre}.");
        await Task.Delay(800);
        mascota.Registrar();
    }
}
