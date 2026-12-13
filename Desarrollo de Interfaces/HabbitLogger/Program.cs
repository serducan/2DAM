using System;
using System.Collections.Generic;
using System.Data;

namespace HolaMundo
{
    internal partial class HabbitLogger
    {
        // CONSULTAS SQL

        // Crea la tabla si no existe
        const string SQL_CREAR_TABLA = @"
            CREATE TABLE IF NOT EXISTS Habito (
                Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre   TEXT    NOT NULL,
                Fecha    TEXT    NOT NULL,
                Cantidad INTEGER NOT NULL
            );";

        // Añade un registro nuevo y devuelve su Id
        const string SQL_INSERTAR = @"
            INSERT INTO Habito (Nombre, Fecha, Cantidad)
            VALUES (@nombre, @fecha, @cantidad);
            SELECT last_insert_rowid();";

        // Muestra todos los registros
        const string SQL_LISTAR = "SELECT * FROM Habito ORDER BY Id;";

        // Cambia el nombre, la fecha y la cantidad de un registro
        const string SQL_ACTUALIZAR = @"
            UPDATE Habito
            SET Nombre = @nombre, Fecha = @fecha, Cantidad = @cantidad
            WHERE Id = @id;";

        // Borra un registro
        const string SQL_ELIMINAR = "DELETE FROM Habito WHERE Id = @id;";

        // OBJETOS QUE USAN TODOS LOS MÉTODOS

        // Base de datos (el fichero se crea solo si no existe)
        static DataBaseManager db = new DataBaseManager(Path.Combine(AppContext.BaseDirectory, "habitos.db"));

        // Para guardar los errores en la base de datos
        static RegistroErrores errores = new RegistroErrores(db);

        // Para guardar las operaciones en el fichero .log
        static RegistroLog log = new RegistroLog();

        public static void Main(string[] args)
        {
            // Creamos la tabla del hábito si no existe
            db.EjecutarNonQuery(SQL_CREAR_TABLA);

            int opcion;

            do
            {
                Console.WriteLine();
                Console.WriteLine("=== BIENVENIDO AL GESTOR DE HÁBITOS ===");
                Console.WriteLine("1. Añadir un hábito");
                Console.WriteLine("2. Quitar un hábito");
                Console.WriteLine("3. Modificar un hábito");
                Console.WriteLine("4. Ver hábitos");
                Console.WriteLine("0. Salir");
                Console.Write("\nSelecciona una de las opciones: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\nPor favor, ingresa un número válido.");
                    opcion = -1; // si no, TryParse deja opcion en 0 y el programa se cerraría
                    continue;
                }

                // Si algo falla, el catch guarda el error y el programa sigue
                try
                {
                    switch (opcion)
                    {
                        case 1:
                            AnadirHabito();
                            break;
                        case 2:
                            QuitarHabito();
                            break;
                        case 3:
                            ModificarHabito();
                            break;
                        case 4:
                            VerHabitos();
                            break;
                        case 0:
                            Console.WriteLine("\n¡Gracias por jugar! Saliendo...");
                            break;
                        default:
                            Console.WriteLine("\nOpción no válida. Inténtalo de nuevo.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nHa ocurrido un error.");
                    errores.Guardar(ex);
                    }

            } while (opcion != 0);
        }

        // MÉTODOS DEL MENÚ

        // Opción 1: añade un registro nuevo
        static void AnadirHabito()
        {
            // Creamos el hábito con los datos que escribe el usuario
            Habito habito = new Habito();
            habito.Nombre = PedirHabito("Nombre del hábito que quieres registrar: ");
            habito.Fecha = PedirFecha();
            habito.Cantidad = PedirEntero("Cantidad: ");

            // Preparamos los parámetros de la consulta
            var parametros = new Dictionary<string, object?>
            {
                ["@nombre"] = habito.Nombre,
                ["@fecha"] = habito.Fecha,
                ["@cantidad"] = habito.Cantidad
            };

            // Guardamos en la base de datos y nos devuelve el Id nuevo
            habito.Id = Convert.ToInt32(db.EjecutarEscalar(SQL_INSERTAR, parametros));

            Console.WriteLine("\nHábito añadido: " + habito.ToString());
            log.Escribir("Añadir hábito: " + habito.ToString());
        }

        // Opción 2: elimina un registro
        static void QuitarHabito()
        {
            int id = PedirEntero("Id a quitar: ");

            var parametros = new Dictionary<string, object?>
            {
                ["@id"] = id
            };

            // Devuelve cuántas filas se han borrado (0 si el Id no existe)
            int eliminadas = db.EjecutarNonQuery(SQL_ELIMINAR, parametros);

            if (eliminadas > 0)
            {
                Console.WriteLine("\nHábito quitado.");
                log.Escribir($"Quitar hábito {id}");
            }
            else
            {
                Console.WriteLine("\nNo existe ese Id.");
            }
        }

        // Opción 3: modifica un registro
        static void ModificarHabito()
        {
            // Pedimos el Id y los datos nuevos
            Habito habito = new Habito();
            habito.Id = PedirEntero("Id a modificar: ");
            habito.Nombre = PedirHabito("Nuevo nombre del hábito: ");
            habito.Fecha = PedirFecha();
            habito.Cantidad = PedirEntero("Cantidad: ");

            var parametros = new Dictionary<string, object?>
            {
                ["@id"] = habito.Id,
                ["@nombre"] = habito.Nombre,
                ["@fecha"] = habito.Fecha,
                ["@cantidad"] = habito.Cantidad
            };

            // Devuelve cuántas filas se han cambiado (0 si el Id no existe)
            int modificadas = db.EjecutarNonQuery(SQL_ACTUALIZAR, parametros);

            if (modificadas > 0)
            {
                Console.WriteLine("\nHábito modificado: " + habito.ToString());
                log.Escribir("Modificar hábito: " + habito.ToString());
            }
            else
            {
                Console.WriteLine("\nNo existe ese Id.");
            }
        }

        // Opción 4: muestra todos los registros
        static void VerHabitos()
        {
            DataTable tabla = db.EjecutarConsulta(SQL_LISTAR);

            if (tabla.Rows.Count == 0)
            {
                Console.WriteLine("\nNo hay hábitos registrados.");
            }

            // Recorremos cada fila, la convertimos en un Habito y la mostramos
            foreach (DataRow fila in tabla.Rows)
            {
                Habito habito = new Habito();
                habito.Id = Convert.ToInt32(fila["Id"]);
                habito.Nombre = Convert.ToString(fila["Nombre"]) ?? "";
                habito.Fecha = Convert.ToString(fila["Fecha"]) ?? "";
                habito.Cantidad = Convert.ToInt32(fila["Cantidad"]);

                Console.WriteLine(habito.ToString());
            }

            log.Escribir("Ver hábitos");
        }

        // Pide un número entero y repite hasta que sea válido
        static int PedirEntero(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);

                if (int.TryParse(Console.ReadLine(), out int numero))
                {
                    return numero;
                }

                Console.WriteLine("Introduce un número entero válido.");
            }
        }

        // Pide el nombre del hábito y repite hasta que no esté vacío
        static string PedirHabito(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string texto = Console.ReadLine() ?? "";

                if (texto != "")
                {
                    return texto;
                }

                Console.WriteLine("El nombre no puede estar vacío.");
            }
        }


        // Pide una fecha y repite hasta que sea válida. Si escribe "hoy" usa la fecha de hoy
        static string PedirFecha()
        {
            while (true)
            {
                Console.Write("Fecha (dd/mm/aaaa) o 'hoy': ");
                string texto = Console.ReadLine() ?? "";

                if (texto == "hoy")
                {
                    return DateTime.Today.ToString("dd/MM/yyyy");
                }

                // TryParse comprueba si la fecha es correcta (por ejemplo, 31/02 no lo es)
                if (DateTime.TryParse(texto, out DateTime fecha))
                {
                    return fecha.ToString("dd/MM/yyyy");
                }

                Console.WriteLine("Fecha incorrecta.");
            }
        }
    }
}
