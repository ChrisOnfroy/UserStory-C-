using ConsoleApp.Models;
using ConsoleApp.Interfaces;

namespace ConsoleApp.Services.Veterinarios;

// Clase abstracta: concentra estado comun de los servicios y exige que cada
// servicio concreto defina su propia forma de atender.
public abstract class ServicioVeterinario : IAtendible
{
    protected ServicioVeterinario(string nombreServicio)
    {
        NombreServicio = nombreServicio;
    }

    public string NombreServicio { get; }

    public abstract void Atender(Paciente paciente, Mascota mascota);
}
