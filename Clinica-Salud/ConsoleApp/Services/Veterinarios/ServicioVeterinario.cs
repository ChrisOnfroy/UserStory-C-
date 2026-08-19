using ConsoleApp.Models;

namespace ConsoleApp.Services.Veterinarios;

public abstract class ServicioVeterinario
{
    protected ServicioVeterinario(string nombreServicio)
    {
        NombreServicio = nombreServicio;
    }

    public string NombreServicio { get; }

    public abstract void Atender(Paciente paciente, Mascota mascota);
}
