using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace ComponentesGC;

public partial class SelectorCantidad : UserControl
{
    // Propiedades de dependencia
    public static readonly DependencyProperty ValorProperty = DependencyProperty.Register(
        nameof(Valor), typeof(int), typeof(SelectorCantidad),
        new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            ValorCambiado, CorregirValor));

    public static readonly DependencyProperty MinimoProperty = DependencyProperty.Register(
        nameof(Minimo), typeof(int), typeof(SelectorCantidad),
        new PropertyMetadata(0, LimiteCambiado), MinimoValido);

    public static readonly DependencyProperty MaximoProperty = DependencyProperty.Register(
        nameof(Maximo), typeof(int), typeof(SelectorCantidad),
        new PropertyMetadata(10, LimiteCambiado), MaximoValido);

    // Evento de dependencia

    public static readonly RoutedEvent CantidadCambiadaEvent = EventManager.RegisterRoutedEvent(
        nameof(CantidadCambiada), RoutingStrategy.Bubble,
        typeof(RoutedPropertyChangedEventHandler<int>), typeof(SelectorCantidad));

    // Propiedades CLR

    [Category("Selector"), Description("Cantidad actual.")]
    public int Valor
    {
        get { return (int)GetValue(ValorProperty); }
        set { SetValue(ValorProperty, value); }
    }

    [Category("Selector"), Description("Valor mínimo (no negativo).")]
    public int Minimo
    {
        get { return (int)GetValue(MinimoProperty); }
        set { SetValue(MinimoProperty, value); }
    }

    [Category("Selector"), Description("Valor máximo (mayor que 0).")]
    public int Maximo
    {
        get { return (int)GetValue(MaximoProperty); }
        set { SetValue(MaximoProperty, value); }
    }

    [Category("Selector"), Description("Se produce cuando cambia Valor.")]
    public event RoutedPropertyChangedEventHandler<int> CantidadCambiada
    {
        add { AddHandler(CantidadCambiadaEvent, value); }
        remove { RemoveHandler(CantidadCambiadaEvent, value); }
    }

    // Constructor

    public SelectorCantidad()
    {
        InitializeComponent();
        ActualizarBotones();
    }

    // Métodos

    public void Reiniciar()
    {
        Valor = Minimo;
    }

    private void Menos_Click(object sender, RoutedEventArgs e)
    {
        Valor--;
    }

    private void Mas_Click(object sender, RoutedEventArgs e)
    {
        Valor++;
    }

    private void ActualizarBotones()
    {
        BotonMenos.IsEnabled = Valor > Minimo;
        BotonMas.IsEnabled = Valor < Maximo;
    }

    private static bool MinimoValido(object valor)
    {
        return (int)valor >= 0;
    }

    private static bool MaximoValido(object valor)
    {
        return (int)valor > 0;
    }

    private static object CorregirValor(DependencyObject d, object v)
    {
        var s = (SelectorCantidad)d;
        return Math.Max(s.Minimo, Math.Min((int)v, s.Maximo));
    }

    private static void ValorCambiado(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var s = (SelectorCantidad)d;
        s.RaiseEvent(new RoutedPropertyChangedEventArgs<int>((int)e.OldValue, (int)e.NewValue, CantidadCambiadaEvent));
        s.ActualizarBotones();
    }

    private static void LimiteCambiado(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        d.CoerceValue(ValorProperty);
        ((SelectorCantidad)d).ActualizarBotones();
    }

}
