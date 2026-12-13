using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace ComandasBarra;

public class ComandaViewModel : INotifyPropertyChanged
{

    /// RUTA DEL ARCHIVO DE DATOS
    private static readonly string Ruta = Path.Combine(AppContext.BaseDirectory, "comanda.json");
    private string _filtro = "";

    /// LISTA DE PRODUCTOS, REGISTRO Y COMANDOS
    public List<ProductoVM> Productos { get; }
    public ObservableCollection<string> Registro { get; } = new ObservableCollection<string>();
    public ICommand BuscarCommand { get; }
    public int Comensales { get; set; } = 1;

    // / PROPIEDADES CALCULADAS: TOTAL, UNIDADES Y LÍNEAS
    public decimal Total
    {
        get
        {
            decimal total = 0;
            foreach (var p in Productos) total += p.Subtotal;
            return total;
        }
    }

    public int Unidades
    {
        get
        {
            int unidades = 0;
            foreach (var p in Productos) unidades += p.Cantidad;
            return unidades;
        }
    }

    public List<ProductoVM> Lineas
    {
        get
        {
            var lineas = new List<ProductoVM>();
            foreach (var p in Productos)
            {
                if (p.Cantidad > 0) lineas.Add(p);
            }
            return lineas;
        }
    }

    /// CONSTRUCTOR: CREA LA LISTA DE PRODUCTOS Y CARGA LOS DATOS GUARDADOS

    public ComandaViewModel()
    {
        Productos = new List<ProductoVM>()
        {
            new ProductoVM("Café solo", 1.10m, "Bebidas", Brushes.SteelBlue, "Productos/cafe-solo.jpg"),
            new ProductoVM("Café con leche", 1.30m, "Bebidas", Brushes.SteelBlue, "Productos/cafe-con-leche.jpg"),
            new ProductoVM("Chocolate caliente", 1.60m, "Bebidas", Brushes.SteelBlue, "Productos/chocolate-caliente.jpg"),
            new ProductoVM("Zumo de naranja", 2.00m, "Bebidas", Brushes.SteelBlue, "Productos/zumo-de-naranja.jpg"),
            new ProductoVM("Agua mineral", 0.80m, "Bebidas", Brushes.SteelBlue, "Productos/agua-mineral.jpg"),
            new ProductoVM("Tostada con tomate", 1.80m, "Tostadas", Brushes.Orange, "Productos/tostada-con-tomate.jpg"),
            new ProductoVM("Mollete con aceite", 1.50m, "Tostadas", Brushes.Orange, "Productos/mollete-con-aceite.jpg"),
            new ProductoVM("Bocadillo de jamón", 3.20m, "Bocadillos", Brushes.SeaGreen, "Productos/bocadillo-de-jamon.jpg"),
            new ProductoVM("Bocadillo de tortilla", 2.80m, "Bocadillos", Brushes.SeaGreen, "Productos/bocadillo-de-tortilla.jpg"),
            new ProductoVM("Croissant", 1.40m, "Dulces", Brushes.DeepPink, "Productos/croissant.jpg"),
            new ProductoVM("Magdalena", 1.20m, "Dulces", Brushes.DeepPink, "Productos/magdalena.jpg"),
            new ProductoVM("Tarta de chocolate", 2.50m, "Dulces", Brushes.DeepPink, "Productos/tarta-de-chocolate.jpg"),
        };

        foreach (var p in Productos)
        {
            p.PropertyChanged += Producto_PropertyChanged;
        }

        CollectionViewSource.GetDefaultView(Productos).Filter = FiltrarProducto;
        BuscarCommand = new RelayCommand(Buscar);

        Cargar();
    }

    /// FILTRO DE PRODUCTOS POR NOMBRE O CATEGORÍA
    private bool FiltrarProducto(object o)
    {
        var p = (ProductoVM)o;
        return p.Nombre.Contains(_filtro, StringComparison.OrdinalIgnoreCase)
            || p.Categoria.Contains(_filtro, StringComparison.OrdinalIgnoreCase);
    }

    /// MÉTODOS DE BÚSQUEDA, NUEVA COMANDA, REGISTRO Y GUARDADO DE DATOS
    private void Buscar(object? texto)
    {
        _filtro = "";
        if (texto != null)
        {
            _filtro = ((string)texto).Trim();
        }
        CollectionViewSource.GetDefaultView(Productos).Refresh();
    }

    private void Producto_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "Cantidad")
        {
            Recalcular();
        }
    }

    public void NuevaComanda()
    {
        foreach (var p in Productos) p.Cantidad = 0;
    }

    public void Registrar(string producto, int antes, int despues)
    {
        Registro.Insert(0, $"{DateTime.Now:HH:mm} · {producto}: {antes} → {despues}");
    }

    public void Guardar()
    {
        var datos = new Dictionary<string, int>();
        foreach (var p in Productos) datos[p.Nombre] = p.Cantidad;
        datos["Comensales"] = Comensales;
        File.WriteAllText(Ruta, JsonSerializer.Serialize(datos));
    }

    private void Cargar()
    {
        try
        {
            var datos = JsonSerializer.Deserialize<Dictionary<string, int>>(File.ReadAllText(Ruta))!;
            Comensales = datos["Comensales"];
            foreach (var p in Productos) p.Cantidad = datos[p.Nombre];
        }
        catch { } // sin archivo o dañado: arranca vacía
    }

    private void Recalcular()
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Total"));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Unidades"));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Lineas"));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
