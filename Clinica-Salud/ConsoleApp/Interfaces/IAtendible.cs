using ConsoleApp.Models;

namespace ConsoleApp.Interfaces;

public interface IAtendible
{
    void Atender(Paciente paciente, Mascota mascota);
}
