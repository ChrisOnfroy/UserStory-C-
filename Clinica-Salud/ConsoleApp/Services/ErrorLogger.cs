namespace ConsoleApp.Services;

public static class ErrorLogger
{
    private const string LogFileName = "errores-clinica.log";

    public static void Registrar(Exception exception, string contexto)
    {
        string mensaje = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {contexto} | {exception.GetType().Name}: {exception.Message}";

        Console.WriteLine($"ERROR: {mensaje}");

        try
        {
            File.AppendAllText(LogFileName, mensaje + Environment.NewLine);
        }
        catch (Exception logException)
        {
            Console.WriteLine($"ERROR: no se pudo escribir el log. Detalle: {logException.Message}");
        }
    }
}
