namespace HolaMundo
{
    // Representa un hábito registrado
    internal class Habito
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Fecha { get; set; } = "";
        public int Cantidad { get; set; }

        // Devuelve el hábito como texto para mostrarlo por pantalla
        public override string ToString()
        {
            return $"[{Id}] {Nombre}, {Fecha}, Cantidad: {Cantidad}";

        }
    }
}
