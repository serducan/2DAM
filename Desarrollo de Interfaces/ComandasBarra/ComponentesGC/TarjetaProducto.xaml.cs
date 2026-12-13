using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ComponentesGC;

public partial class TarjetaProducto : UserControl
{

    // Dependencias de propiedades
    public static readonly DependencyProperty NombreProperty = DependencyProperty.Register(
        nameof(Nombre), typeof(string), typeof(TarjetaProducto), new PropertyMetadata("Producto"));

    public static readonly DependencyProperty PrecioProperty = DependencyProperty.Register(
        nameof(Precio), typeof(decimal), typeof(TarjetaProducto),
        new PropertyMetadata(0m, Recalcular), PrecioValido);

    public static readonly DependencyProperty ColorCategoriaProperty = DependencyProperty.Register(
        nameof(ColorCategoria), typeof(Brush), typeof(TarjetaProducto), new PropertyMetadata(Brushes.Gray));

    public static readonly DependencyProperty ImagenProperty = DependencyProperty.Register(
        nameof(Imagen), typeof(ImageSource), typeof(TarjetaProducto), new PropertyMetadata(null));

    public static readonly DependencyProperty CantidadProperty = DependencyProperty.Register(
        nameof(Cantidad), typeof(int), typeof(TarjetaProducto),
        new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, Recalcular));

    private static readonly DependencyPropertyKey SubtotalPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(Subtotal), typeof(decimal), typeof(TarjetaProducto), new PropertyMetadata(0m));
    public static readonly DependencyProperty SubtotalProperty = SubtotalPropertyKey.DependencyProperty;

    // Propiedades CLR

    [Category("Producto"), Description("Nombre que se muestra.")]
    public string Nombre
    {
        get { return (string)GetValue(NombreProperty); }
        set { SetValue(NombreProperty, value); }
    }

    [Category("Producto"), Description("Precio en euros (no negativo).")]
    public decimal Precio
    {
        get { return (decimal)GetValue(PrecioProperty); }
        set { SetValue(PrecioProperty, value); }
    }

    [Category("Producto"), Description("Color de la categoría.")]
    public Brush ColorCategoria
    {
        get { return (Brush)GetValue(ColorCategoriaProperty); }
        set { SetValue(ColorCategoriaProperty, value); }
    }

    [Category("Producto"), Description("Foto del producto.")]
    public ImageSource Imagen
    {
        get { return (ImageSource)GetValue(ImagenProperty); }
        set { SetValue(ImagenProperty, value); }
    }

    [Category("Producto"), Description("Unidades pedidas.")]
    public int Cantidad
    {
        get { return (int)GetValue(CantidadProperty); }
        set { SetValue(CantidadProperty, value); }
    }

    [Category("Producto"), Description("Precio × Cantidad (solo lectura).")]
    public decimal Subtotal
    {
        get { return (decimal)GetValue(SubtotalProperty); }
    }

    // Constructor

    public TarjetaProducto()
    {
        InitializeComponent();
    }

    // Métodos

    private static bool PrecioValido(object valor)
    {
        return (decimal)valor >= 0;
    }

    private static void Recalcular(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var t = (TarjetaProducto)d;
        t.SetValue(SubtotalPropertyKey, t.Precio * t.Cantidad);
    }
}
