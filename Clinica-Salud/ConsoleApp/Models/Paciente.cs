using ConsoleApp.Interfaces;

namespace ConsoleApp.Models;

// Paciente usa interfaces porque puede participar en capacidades independientes:
// registrarse en el sistema y recibir notificaciones sin depender de una jerarquia rigida.
public class Paciente : IRegistrable, INotificable
{
    private int _id;
    private string _nombre;
    private int _edad;
    private string _direccion;
    private string _telefono;
    private string _sintoma;
    private readonly List<Mascota> _mascotas;

    public Paciente()
    {
        _nombre = string.Empty;
        _direccion = string.Empty;
        _telefono = string.Empty;
        _sintoma = string.Empty;
        _mascotas = new List<Mascota>();
    }

    public Paciente(int id, string nombre, int edad, string direccion, string telefono, string sintoma)
        : this()
    {
        Id = id;
        Nombre = nombre;
        Edad = edad;
        Direccion = direccion;
        Telefono = telefono;
        Sintoma = sintoma;
    }

    public int Id
    {
        get => _id;
        set => _id = value < 0 ? 0 : value;
    }

    public string Nombre
    {
        get => _nombre;
        set => _nombre = string.IsNullOrWhiteSpace(value) ? "Sin nombre" : value.Trim();
    }

    public int Edad
    {
        get => _edad;
        set => _edad = value < 0 ? 0 : value;
    }

    public string Direccion
    {
        get => _direccion;
        set => _direccion = string.IsNullOrWhiteSpace(value) ? "Sin direccion" : value.Trim();
    }

    public string Telefono
    {
        get => _telefono;
        set => _telefono = string.IsNullOrWhiteSpace(value) ? "Sin telefono" : value.Trim();
    }

    public string Sintoma
    {
        get => _sintoma;
        set => _sintoma = string.IsNullOrWhiteSpace(value) ? "Sin sintoma" : value.Trim();
    }

    public List<Mascota> Mascotas => _mascotas;

    public void AgregarMascota(Mascota mascota)
    {
        mascota.Dueno = this;
        _mascotas.Add(mascota);
    }

    public bool EliminarMascota(string nombreMascota)
    {
        Mascota? mascota = _mascotas.FirstOrDefault(m => m.Nombre.Equals(nombreMascota, StringComparison.OrdinalIgnoreCase));

        if (mascota == null)
        {
            return false;
        }

        mascota.Dueno = null;
        return _mascotas.Remove(mascota);
    }

    public void MostrarInformacion()
    {
        MostrarInformacion(false);
    }

    public void MostrarInformacion(bool mostrarTelefonoCompleto)
    {
        Console.WriteLine($"Id: {Id}");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Edad: {Edad}");
        Console.WriteLine($"Direccion: {Direccion}");
        Console.WriteLine($"Telefono: {(mostrarTelefonoCompleto ? Telefono : ObtenerTelefonoProtegido())}");
        Console.WriteLine($"Sintoma: {Sintoma}");
        Console.WriteLine("Mascotas:");

        foreach (Mascota mascota in Mascotas)
        {
            Console.WriteLine($"  - {mascota.Nombre} ({mascota.Especie}, {mascota.Raza}, {mascota.Edad} anos)");
        }
    }

    public void Registrar()
    {
        Console.WriteLine($"Paciente registrado: {Nombre}");
    }

    public void EnviarNotificacion(string mensaje)
    {
        Console.WriteLine($"Recordatorio para {Nombre} al telefono {ObtenerTelefonoProtegido()}: {mensaje}");
    }

    private string ObtenerTelefonoProtegido()
    {
        if (Telefono.Length <= 4)
        {
            return "****";
        }

        return $"******{Telefono[^4..]}";
    }
}
