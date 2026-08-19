namespace ConsoleApp.Models;

public class Animal
{
    protected string _nombre = string.Empty;
    protected int _edad;
    protected string _especie = string.Empty;

    public Animal()
    {
        _nombre = string.Empty;
        _edad = 0;
        _especie = string.Empty;
    }

    public Animal(string nombre, int edad, string especie)
        : this()
    {
        Nombre = nombre;
        Edad = edad;
        Especie = especie;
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

    public string Especie
    {
        get => _especie;
        set => _especie = string.IsNullOrWhiteSpace(value) ? "Sin especie" : value.Trim();
    }

    public virtual string EmitirSonido()
    {
        return "Sonido generico de animal";
    }
}
