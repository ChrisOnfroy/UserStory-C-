using ConsoleApp.Interfaces;
using ConsoleApp.Models;

namespace ConsoleApp.Services.Veterinarios;

public class Vacunacion : ServicioVeterinario, IAtendible
{
    public Vacunacion()
        : base("Vacunacion")
    {
    }

    public override void Atender(Paciente paciente, Mascota mascota)
    {
        Console.WriteLine($"{NombreServicio}: se aplica vacuna a {mascota.Nombre}, mascota de {paciente.Nombre}.");
    }
}
