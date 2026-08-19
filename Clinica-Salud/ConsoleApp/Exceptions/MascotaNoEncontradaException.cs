namespace ConsoleApp.Exceptions;

public class MascotaNoEncontradaException : Exception
{
    public MascotaNoEncontradaException(string nombreMascota)
        : base($"No se encontro una mascota con el nombre '{nombreMascota}'.")
    {
        NombreMascota = nombreMascota;
    }

    public string NombreMascota { get; }
}
