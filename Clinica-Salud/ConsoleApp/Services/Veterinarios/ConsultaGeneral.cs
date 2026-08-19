using ConsoleApp.Interfaces;
using ConsoleApp.Models;

namespace ConsoleApp.Services.Veterinarios;

public class ConsultaGeneral : ServicioVeterinario, IAtendible
{
    public ConsultaGeneral()
        : base("Consulta general")
    {
    }

    public override void Atender(Paciente paciente, Mascota mascota)
    {
        Console.WriteLine($"{NombreServicio}: se revisa a {mascota.Nombre}, mascota de {paciente.Nombre}.");
    }
}
