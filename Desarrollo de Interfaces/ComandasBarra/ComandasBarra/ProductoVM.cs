using System.ComponentModel;
using System.Windows.Media;

namespace ComandasBarra;

// CLASE DE PRODUCTO CON PROPIEDADES Y NOTIFICACIÓN DE CAMBIOS
public class ProductoVM : INotifyPropertyChanged
{
    public string Nombre { get; }
    public decimal Precio { get; }
    public string Categoria { get; }
    public Brush Color { get; }
    public string Imagen { get; }

    public ProductoVM(string nombre, decimal precio, string categoria, Brush color, string imagen)
    {
        Nombre = nombre;
        Precio = precio;
        Categoria = categoria;
        Color = color;
        Imagen = "pack://application:,,,/Assets/" + imagen;
    }

    public decimal Subtotal
    {
        get { return Precio * Cantidad; }
    }

    private int _cantidad;
    public int Cantidad
    {
        get { return _cantidad; }
        set
        {
            _cantidad = value;
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs("Cantidad"));
                PropertyChanged(this, new PropertyChangedEventArgs("Subtotal"));
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
