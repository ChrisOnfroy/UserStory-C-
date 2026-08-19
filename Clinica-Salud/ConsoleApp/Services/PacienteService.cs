using ConsoleApp.Exceptions;
using ConsoleApp.Interfaces;
using ConsoleApp.Models;
using ConsoleApp.Services.Veterinarios;

namespace ConsoleApp.Services;

public class PacienteService
{
    public List<Paciente> CrearPacientesDeEjemplo()
    {
        Paciente laura = new Paciente(1, "Laura Gomez", 31, "Calle 10 #15-20", "3001112233", "Fiebre");
        laura.AgregarMascota(new Mascota("Max", 5, "Perro", "Labrador"));
        laura.AgregarMascota(new Mascota("Luna", 2, "Gato", "Criollo"));

        Paciente carlos = new Paciente(2, "Carlos Ruiz", 24, "Carrera 8 #22-11", "3002223344", "Vomito");
        carlos.AgregarMascota(new Mascota("Mia", 3, "Gato", "Siames"));

        Paciente andrea = new Paciente(3, "Andrea Perez", 42, "Avenida Central #45-02", "3003334455", "Dolor abdominal");
        andrea.AgregarMascota(new Mascota("Rocky", 7, "Perro", ""));

        Paciente mateo = new Paciente(4, "Mateo Torres", 19, "Diagonal 3 #9-30", "3004445566", "Alergia");
        mateo.AgregarMascota(new Mascota("Kiwi", 1, "Ave", "Canario"));

        Paciente sofia = new Paciente(5, "Sofia Martinez", 35, "Transversal 18 #4-50", "3005556677", "Cojera");
        sofia.AgregarMascota(new Mascota("Nala", 4, "Perro", "Criollo"));

        return new List<Paciente> { laura, carlos, andrea, mateo, sofia };
    }

    public void RegistrarPaciente(List<Paciente> lista)
    {
        Console.WriteLine("\n--- Registrar paciente ---");

        int id = lista.Count == 0 ? 1 : lista.Max(p => p.Id) + 1;
        string nombre = LeerTexto("Nombre del paciente: ", "El nombre no puede estar vacio.");
        int edad = LeerEntero("Edad del paciente: ");
        string direccion = LeerTexto("Direccion del paciente: ", "La direccion no puede estar vacia.");
        string telefono = LeerTexto("Telefono del dueno: ", "El telefono no puede estar vacio.");
        string sintoma = LeerTexto("Sintoma: ", "El sintoma no puede estar vacio.");

        Paciente paciente = new Paciente(id, nombre, edad, direccion, telefono, sintoma);
        RegistrarMascotas(paciente);
        paciente.Registrar();

        lista.Add(paciente);

        Console.WriteLine("\nPaciente agregado correctamente a la lista.");
    }

    public void ModificarPaciente(List<Paciente> lista)
    {
        Console.WriteLine("\n--- Modificar paciente ---");

        int id = LeerEntero("Ingrese el ID del paciente: ");
        Paciente? paciente = lista.FirstOrDefault(p => p.Id == id);

        if (paciente == null)
        {
            Console.WriteLine("Paciente no encontrado.");
            return;
        }

        paciente.Nombre = LeerTexto("Nuevo nombre del paciente: ", "El nombre no puede estar vacio.");
        paciente.Edad = LeerEntero("Nueva edad del paciente: ");
        paciente.Direccion = LeerTexto("Nueva direccion del paciente: ", "La direccion no puede estar vacia.");
        paciente.Telefono = LeerTexto("Nuevo telefono del dueno: ", "El telefono no puede estar vacio.");
        paciente.Sintoma = LeerTexto("Nuevo sintoma: ", "El sintoma no puede estar vacio.");

        paciente.Mascotas.Clear();
        RegistrarMascotas(paciente);

        Console.WriteLine("\nPaciente modificado correctamente en la lista.");
    }

    public void EliminarPaciente(List<Paciente> lista)
    {
        Console.WriteLine("\n--- Eliminar paciente ---");

        int id = LeerEntero("Ingrese el ID del paciente: ");
        Paciente? paciente = lista.FirstOrDefault(p => p.Id == id);

        if (paciente == null)
        {
            Console.WriteLine("Paciente no encontrado.");
            return;
        }

        lista.Remove(paciente);
        Console.WriteLine("Paciente eliminado correctamente de la lista.");
    }

    public void ListarPacientes(List<Paciente> lista)
    {
        Console.WriteLine("\n--- Lista de pacientes ---");

        foreach (Paciente paciente in lista)
        {
            paciente.MostrarInformacion();
            Console.WriteLine("-------------------------");
        }
    }

    public Dictionary<int, Paciente> CrearDiccionarioPorId(List<Paciente> lista)
    {
        return lista.ToDictionary(paciente => paciente.Id);
    }

    public void BuscarPacientePorId(Dictionary<int, Paciente> pacientesPorId)
    {
        Console.WriteLine("\n--- Buscar paciente por ID con Dictionary<int, Paciente> ---");

        int id = LeerEntero("Ingrese el ID del paciente: ");

        if (pacientesPorId.TryGetValue(id, out Paciente? paciente))
        {
            paciente.MostrarInformacion();
        }
        else
        {
            Console.WriteLine("Paciente no encontrado.");
        }
    }

    public void BuscarPacientePorNombre(List<Paciente> lista, string nombre)
    {
        Console.WriteLine("\n--- Buscar paciente ---");

        Paciente? pacienteEncontrado = lista.FirstOrDefault(
            p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)
        );

        if (pacienteEncontrado != null)
        {
            pacienteEncontrado.MostrarInformacion();
        }
        else
        {
            Console.WriteLine("Paciente no encontrado.");
        }
    }

    public void BuscarMascotaEnPaciente(List<Paciente> pacientes)
    {
        Console.WriteLine("\n--- Buscar mascota con excepcion personalizada ---");

        try
        {
            int id = LeerEntero("Ingrese el ID del paciente: ");
            string nombreMascota = LeerTexto("Nombre de la mascota: ", "El nombre de la mascota no puede estar vacio.");
            Paciente? paciente = pacientes.FirstOrDefault(p => p.Id == id);

            if (paciente == null)
            {
                Console.WriteLine("Paciente no encontrado.");
                return;
            }

            Mascota mascota = BuscarMascotaPorNombre(paciente, nombreMascota);
            Console.WriteLine("Mascota encontrada:");
            mascota.MostrarInformacion();
        }
        catch (MascotaNoEncontradaException exception)
        {
            ErrorLogger.Registrar(exception, "Busqueda de mascota");
            Console.WriteLine("Revise el nombre de la mascota e intentelo de nuevo.");
        }
        finally
        {
            Console.WriteLine("La busqueda de mascota finalizo.");
        }
    }

    public void MostrarDemoPoo()
    {
        Console.WriteLine("\n--- Demo POO: objetos, relaciones, polimorfismo y abstraccion ---");

        Paciente pacienteDemo = new Paciente(100, "Diana Rojas", 28, "Calle 80 #12-40", "3017778899", "Control preventivo");
        pacienteDemo.AgregarMascota(new Mascota("Toby", 6, "Perro", "Beagle"));
        pacienteDemo.AgregarMascota(new Mascota("Mishi", 2, "Gato", "Persa"));

        Console.WriteLine("\nRelacion uno-a-muchos entre Paciente y Mascota:");
        pacienteDemo.MostrarInformacion();

        Console.WriteLine("\nInterface IRegistrable en Paciente y Mascota:");
        pacienteDemo.Registrar();
        foreach (Mascota mascota in pacienteDemo.Mascotas)
        {
            mascota.Registrar();
        }

        Console.WriteLine("\nMultiples interfaces en una misma clase:");
        IRegistrable registrable = pacienteDemo;
        INotificable notificable = pacienteDemo;
        registrable.Registrar();
        notificable.EnviarNotificacion("Tiene una cita veterinaria programada para manana.");

        Console.WriteLine("\nPolimorfismo por sobrescritura de EmitirSonido():");
        List<Animal> animales = pacienteDemo.Mascotas.Cast<Animal>().ToList();
        foreach (Animal animal in animales)
        {
            Console.WriteLine($"{animal.Nombre} ({animal.Especie}) dice: {animal.EmitirSonido()}");
        }

        Console.WriteLine("\nPolimorfismo por sobrecarga de MostrarInformacion():");
        pacienteDemo.MostrarInformacion();
        pacienteDemo.MostrarInformacion(true);

        Console.WriteLine("\nAbstraccion con ServicioVeterinario:");
        List<IAtendible> servicios = new List<IAtendible>
        {
            new ConsultaGeneral(),
            new Vacunacion()
        };

        foreach (IAtendible servicio in servicios)
        {
            servicio.Atender(pacienteDemo, pacienteDemo.Mascotas.First());
        }
    }

    public void MostrarDemoExcepcionesYDebug()
    {
        Console.WriteLine("\n--- Demo de depuracion y manejo estructurado de excepciones ---");
        Console.WriteLine("Puntos sugeridos de breakpoint:");
        Console.WriteLine("1. Antes de llamar a ProvocarDivisionEntreCero().");
        Console.WriteLine("2. Dentro del catch DivideByZeroException.");
        Console.WriteLine("3. Dentro del finally para confirmar que siempre se ejecuta.");

        try
        {
            int numerador = 10;
            int denominador = 0;

            // Error forzado para practicar depuracion: inspeccione numerador y denominador antes de continuar.
            int resultado = ProvocarDivisionEntreCero(numerador, denominador);
            Console.WriteLine($"Resultado: {resultado}");
        }
        catch (DivideByZeroException exception)
        {
            ErrorLogger.Registrar(exception, "Demo de depuracion");
            Console.WriteLine("No es posible dividir entre cero. Corrija el denominador durante la depuracion.");
        }
        catch (Exception exception)
        {
            ErrorLogger.Registrar(exception, "Error inesperado en demo de depuracion");
            Console.WriteLine("Ocurrio un error inesperado durante la demo.");
        }
        finally
        {
            Console.WriteLine("Finally: limpieza de recursos o cierre de operaciones temporales.");
        }
    }

    public void MostrarConsultasLinq(List<Paciente> pacientes)
    {
        if (!pacientes.Any())
        {
            Console.WriteLine("\nNo hay pacientes registrados para consultar.");
            return;
        }

        Console.WriteLine("\n--- Consultas LINQ con sintaxis de metodos ---");

        // Where filtra pacientes por edad.
        var mayoresDe30 = pacientes.Where(paciente => paciente.Edad > 30);
        MostrarResumenPacientes("Pacientes mayores de 30", mayoresDe30);

        // Where filtra pacientes que tengan al menos una mascota de especie Perro.
        var pacientesConPerro = pacientes
            .Where(paciente => paciente.Mascotas.Any(mascota => EsEspecie(mascota, "Perro")))
            .OrderBy(paciente => paciente.Edad);
        MostrarResumenPacientes("Pacientes con una o varias mascotas Perro ordenados por edad", pacientesConPerro);

        // Select proyecta solo los nombres de pacientes.
        var nombres = pacientes.Select(paciente => paciente.Nombre);
        MostrarTexto("Solo nombres de pacientes", nombres);

        // OrderByDescending ordena los pacientes del mayor al menor.
        var porEdadDescendente = pacientes.OrderByDescending(paciente => paciente.Edad);
        MostrarResumenPacientes("Pacientes ordenados por edad descendente", porEdadDescendente);

        // GroupBy organiza las mascotas por especie.
        var gruposPorEspecie = pacientes
            .SelectMany(paciente => paciente.Mascotas.Select(mascota => new { Paciente = paciente, MascotaAsignada = mascota }))
            .GroupBy(registro => registro.MascotaAsignada.Especie);
        Console.WriteLine("\nMascotas agrupadas por especie:");
        foreach (var grupo in gruposPorEspecie)
        {
            Console.WriteLine($"{grupo.Key}: {grupo.Count()} mascota(s)");
            foreach (var registro in grupo)
            {
                Console.WriteLine($"  - {registro.MascotaAsignada.Nombre}, dueno {registro.Paciente.Nombre}");
            }
        }

        Console.WriteLine("\n--- Consultas LINQ con sintaxis de consulta ---");

        // Sintaxis de consulta: filtra mascotas gato y ordena por nombre del paciente.
        var gatosOrdenados =
            from paciente in pacientes
            from mascota in paciente.Mascotas
            where mascota.Especie.Equals("Gato", StringComparison.OrdinalIgnoreCase)
            orderby paciente.Nombre
            select $"{paciente.Nombre} - {mascota.Nombre} ({mascota.Especie})";
        MostrarTexto("Pacientes con mascotas Gato ordenados por nombre", gatosOrdenados);

        // Sintaxis de consulta: proyecta nombre del dueno, mascota y especie.
        var datosBasicos =
            from paciente in pacientes
            from mascota in paciente.Mascotas
            orderby mascota.Especie, paciente.Nombre
            select $"{paciente.Nombre} - {mascota.Nombre} ({mascota.Especie})";
        MostrarTexto("Proyeccion de dueno, mascota y especie", datosBasicos);

        Console.WriteLine("\n--- Metodos clave de LINQ ---");

        // First obtiene el primer paciente que cumple una condicion.
        if (pacientes.Any(paciente => paciente.Mascotas.Any(mascota => EsEspecie(mascota, "Perro"))))
        {
            Paciente primerPacienteConPerro = pacientes.First(paciente => paciente.Mascotas.Any(mascota => EsEspecie(mascota, "Perro")));
            Console.WriteLine($"First: primer paciente con perro: {primerPacienteConPerro.Nombre}");
        }
        else
        {
            Console.WriteLine("First: no hay pacientes con perro.");
        }

        // FirstOrDefault evita errores si no hay coincidencias.
        Paciente? primerPacienteConReptil = pacientes.FirstOrDefault(paciente => paciente.Mascotas.Any(mascota => EsEspecie(mascota, "Reptil")));
        Console.WriteLine($"FirstOrDefault: primer paciente con reptil: {(primerPacienteConReptil == null ? "No existe" : primerPacienteConReptil.Nombre)}");

        // Any verifica si existe al menos una mascota sin raza definida.
        bool existeSinRaza = pacientes.SelectMany(paciente => paciente.Mascotas).Any(mascota => string.IsNullOrWhiteSpace(mascota.Raza));
        Console.WriteLine($"Any: existe mascota sin raza definida: {existeSinRaza}");

        // All verifica que todos los pacientes tengan telefono registrado.
        bool todosConTelefono = pacientes.All(paciente => !string.IsNullOrWhiteSpace(paciente.Telefono));
        Console.WriteLine($"All: todos tienen telefono: {todosConTelefono}");

        // Count cuenta cuantas mascotas son de especie Perro.
        int cantidadPerros = pacientes.SelectMany(paciente => paciente.Mascotas).Count(mascota => EsEspecie(mascota, "Perro"));
        Console.WriteLine($"Count: mascotas perro: {cantidadPerros}");

        Console.WriteLine("\n--- Consultas encadenadas y problemas practicos ---");

        // Consulta encadenada: filtra perros, ordena por edad del paciente y muestra solo nombre y telefono.
        var duenosDePerros = pacientes
            .Where(paciente => paciente.Mascotas.Any(mascota => EsEspecie(mascota, "Perro")))
            .OrderBy(paciente => paciente.Edad)
            .Select(paciente => $"{paciente.Nombre} - Telefono: {paciente.Telefono}");
        MostrarTexto("Duenos de perros ordenados por edad", duenosDePerros);

        // OrderBy y First encuentran el paciente mas joven.
        Paciente masJoven = pacientes.OrderBy(paciente => paciente.Edad).First();
        Console.WriteLine($"Paciente mas joven: {masJoven.Nombre}, {masJoven.Edad} anos");

        // OrderByDescending y First encuentran el paciente de mayor edad.
        Paciente mayorEdad = pacientes.OrderByDescending(paciente => paciente.Edad).First();
        Console.WriteLine($"Paciente de mayor edad: {mayorEdad.Nombre}, {mayorEdad.Edad} anos");

        // GroupBy y Count calculan cuantas mascotas hay de cada especie.
        var cantidadPorEspecie = pacientes
            .SelectMany(paciente => paciente.Mascotas)
            .GroupBy(mascota => mascota.Especie)
            .Select(grupo => $"{grupo.Key}: {grupo.Count()}");
        MostrarTexto("Cantidad de mascotas por especie", cantidadPorEspecie);

        // Select transforma los nombres a mayusculas y OrderBy los ordena alfabeticamente.
        var nombresMayuscula = pacientes
            .Select(paciente => paciente.Nombre.ToUpper())
            .OrderBy(nombre => nombre);
        MostrarTexto("Nombres en mayusculas ordenados alfabeticamente", nombresMayuscula);
    }

    private static void RegistrarMascotas(Paciente paciente)
    {
        int cantidadMascotas = LeerEntero("Cantidad de mascotas del paciente: ");

        while (cantidadMascotas == 0)
        {
            Console.WriteLine("El paciente debe tener al menos una mascota.");
            cantidadMascotas = LeerEntero("Cantidad de mascotas del paciente: ");
        }

        for (int i = 1; i <= cantidadMascotas; i++)
        {
            Console.WriteLine($"\nMascota #{i}");
            string nombreMascota = LeerTexto("Nombre de la mascota: ", "El nombre de la mascota no puede estar vacio.");
            int edadMascota = LeerEntero("Edad de la mascota: ");
            string especie = LeerTexto("Especie de la mascota: ", "La especie no puede estar vacia.");

            Console.Write("Raza de la mascota (puede quedar vacia): ");
            string raza = Console.ReadLine() ?? string.Empty;

            Mascota mascota = new Mascota(nombreMascota, edadMascota, especie, raza);
            paciente.AgregarMascota(mascota);
            mascota.Registrar();
        }
    }

    private static bool EsEspecie(Mascota mascota, string especie)
    {
        return mascota.Especie.Equals(especie, StringComparison.OrdinalIgnoreCase);
    }

    private static Mascota BuscarMascotaPorNombre(Paciente paciente, string nombreMascota)
    {
        Mascota? mascota = paciente.Mascotas.FirstOrDefault(m => m.Nombre.Equals(nombreMascota, StringComparison.OrdinalIgnoreCase));

        if (mascota == null)
        {
            throw new MascotaNoEncontradaException(nombreMascota);
        }

        return mascota;
    }

    private static int ProvocarDivisionEntreCero(int numerador, int denominador)
    {
        return numerador / denominador;
    }

    private static void MostrarResumenPacientes(string titulo, IEnumerable<Paciente> pacientes)
    {
        Console.WriteLine($"\n{titulo}:");
        foreach (Paciente paciente in pacientes)
        {
            string mascotas = string.Join(", ", paciente.Mascotas.Select(m => $"{m.Nombre} ({m.Especie})"));
            Console.WriteLine($"- {paciente.Nombre}, {paciente.Edad} anos, mascotas: {mascotas}");
        }
    }

    private static void MostrarTexto(string titulo, IEnumerable<string> valores)
    {
        Console.WriteLine($"\n{titulo}:");
        foreach (string valor in valores)
        {
            Console.WriteLine($"- {valor}");
        }
    }

    private static string LeerTexto(string mensaje, string error)
    {
        string? valor;

        do
        {
            Console.Write(mensaje);
            valor = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(valor))
            {
                Console.WriteLine(error);
            }
        } while (string.IsNullOrWhiteSpace(valor));

        return valor.Trim();
    }

    private static int LeerEntero(string mensaje)
    {
        while (true)
        {
            try
            {
                Console.Write(mensaje);
                string? entrada = Console.ReadLine();
                int valor = int.Parse(entrada ?? string.Empty);

                if (valor < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(valor), "El numero no puede ser negativo.");
                }

                return valor;
            }
            catch (FormatException exception)
            {
                ErrorLogger.Registrar(exception, "Entrada numerica invalida");
                Console.WriteLine("Ingrese un numero entero valido.");
            }
            catch (OverflowException exception)
            {
                ErrorLogger.Registrar(exception, "Entrada numerica fuera de rango");
                Console.WriteLine("El numero ingresado es demasiado grande.");
            }
            catch (ArgumentOutOfRangeException exception)
            {
                ErrorLogger.Registrar(exception, "Entrada numerica negativa");
                Console.WriteLine("Ingrese un numero mayor o igual a cero.");
            }
            finally
            {
                // Finally confirma que se ejecuta una accion de cierre despues de cada intento de lectura.
                Console.WriteLine("Validacion de entrada finalizada.");
            }
        }
    }
}
