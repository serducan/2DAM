namespace HolaMundo;

// Clase que guarda los errores del programa en la tabla Errores
public class RegistroErrores
{
    // Crea la tabla de errores si no existe
    private const string SQL_CREAR_TABLA = @"
        CREATE TABLE IF NOT EXISTS Errores (
            Id        INTEGER PRIMARY KEY AUTOINCREMENT,
            FechaHora TEXT    NOT NULL,
            Mensaje   TEXT    NOT NULL
        );";

    // Guarda un error nuevo
    private const string SQL_INSERTAR = @"
        INSERT INTO Errores (FechaHora, Mensaje)
        VALUES (@fechaHora, @mensaje);";

    private readonly DataBaseManager _db;

    // Constructor: guarda la base de datos y crea la tabla
    public RegistroErrores(DataBaseManager db)
    {
        _db = db;
        _db.EjecutarNonQuery(SQL_CREAR_TABLA);
    }

    // Guarda en la tabla la fecha, la hora y el mensaje del error
    public void Guardar(Exception ex)
    {
        var parametros = new Dictionary<string, object?>
        {
            ["@fechaHora"] = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
            ["@mensaje"] = ex.Message
        };

        _db.EjecutarNonQuery(SQL_INSERTAR, parametros);
    }
}
