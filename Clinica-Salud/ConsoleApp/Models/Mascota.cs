using ConsoleApp.Interfaces;

namespace ConsoleApp.Models;

// Mascota hereda de Animal para reutilizar estado comun y tambien implementa
// IRegistrable para poder registrarse igual que otras entidades del sistema.
public class Mascota : Animal, IRegistrable
{
    private string _raza = string.Empty;
    private Paciente? _dueno;

    public Mascota()
        : base()
    {
        _raza = string.Empty;
    }

    public Mascota(string nombre, int edad, string especie, string raza)
        : base(nombre, edad, especie)
    {
        Raza = raza;
    }

    public string Raza
    {
        get => _raza;
        set => _raza = value?.Trim() ?? string.Empty;
    }

    public Paciente? Dueno
    {
        get => _dueno;
        set => _dueno = value;
    }

    public override string EmitirSonido()
    {
        return Especie.ToLower() switch
        {
            "perro" => "Guau",
            "gato" => "Miau",
            "ave" => "Pio",
            _ => "Sonido desconocido"
        };
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Mascota: {Nombre}");
        Console.WriteLine($"Especie: {Especie}");
        Console.WriteLine($"Raza: {(string.IsNullOrWhiteSpace(Raza) ? "Sin raza definida" : Raza)}");
        Console.WriteLine($"Edad: {Edad}");
        Console.WriteLine($"Dueno: {Dueno?.Nombre ?? "Sin dueno asignado"}");
        Console.WriteLine($"Sonido: {EmitirSonido()}");
    }

    public void Registrar()
    {
        Console.WriteLine($"Mascota registrada: {Nombre} ({Especie})");
    }
}
