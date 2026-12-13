namespace HolaMundo;

// Clase que guarda lo que hace el usuario en un fichero .log (uno por día)
public class RegistroLog
{
    // Carpeta donde se guardan los logs
    private readonly string _carpeta = Path.Combine(AppContext.BaseDirectory, "logs");

    // Escribe una línea en el log de hoy
    public void Escribir(string operacion)
    {
        // Crea la carpeta logs si no existe
        Directory.CreateDirectory(_carpeta);

        // El nombre del fichero es la fecha de hoy, por ejemplo 13_10_2026.log
        string ruta = Path.Combine(_carpeta, DateTime.Now.ToString("dd_MM_yyyy") + ".log");

        // Añade la línea al final del fichero (si no existe, lo crea)
        File.AppendAllText(ruta, $"[{DateTime.Now:HH:mm:ss}] {operacion}{Environment.NewLine}");
    }
}
