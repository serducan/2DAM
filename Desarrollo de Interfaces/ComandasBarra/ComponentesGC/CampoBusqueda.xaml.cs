using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ComponentesGC;

public partial class CampoBusqueda : UserControl
{

    // Dependencias y eventos
    public static readonly DependencyProperty TextoProperty = DependencyProperty.Register(
        nameof(Texto), typeof(string), typeof(CampoBusqueda),
        new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, AlCambiarTexto));

    public static readonly DependencyProperty TextoMarcadorProperty = DependencyProperty.Register(
        nameof(TextoMarcador), typeof(string), typeof(CampoBusqueda), new PropertyMetadata("Buscar..."));

    public static readonly DependencyProperty BuscarCommandProperty = DependencyProperty.Register(
        nameof(BuscarCommand), typeof(ICommand), typeof(CampoBusqueda));

    public static readonly RoutedEvent BuscarEvent = EventManager.RegisterRoutedEvent(
        nameof(Buscar), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(CampoBusqueda));

    // Propiedades y eventos públicos

    [Category("Búsqueda"), Description("Texto escrito en el campo.")]
    public string Texto
    {
        get { return (string)GetValue(TextoProperty); }
        set { SetValue(TextoProperty, value); }
    }

    [Category("Búsqueda"), Description("Texto de ayuda cuando el campo está vacío.")]
    public string TextoMarcador
    {
        get { return (string)GetValue(TextoMarcadorProperty); }
        set { SetValue(TextoMarcadorProperty, value); }
    }

    [Category("Búsqueda"), Description("Comando que se ejecuta al pulsar Intro, con el texto como parámetro.")]
    public ICommand? BuscarCommand
    {
        get { return (ICommand?)GetValue(BuscarCommandProperty); }
        set { SetValue(BuscarCommandProperty, value); }
    }

    [Category("Búsqueda"), Description("Se produce al pulsar Intro.")]
    public event RoutedEventHandler Buscar
    {
        add { AddHandler(BuscarEvent, value); }
        remove { RemoveHandler(BuscarEvent, value); }
    }

    // Constructor y manejadores de eventos
    public CampoBusqueda()
    {
        InitializeComponent();
    }

    private static void AlCambiarTexto(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var c = (CampoBusqueda)d;
        bool vacio = string.IsNullOrEmpty((string?)e.NewValue);
        c.Marcador.Visibility = vacio ? Visibility.Visible : Visibility.Collapsed;
        c.Borrar.Visibility = vacio ? Visibility.Collapsed : Visibility.Visible;
    }

    private void Caja_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        RaiseEvent(new RoutedEventArgs(BuscarEvent));
        if (BuscarCommand != null && BuscarCommand.CanExecute(Texto))
        {
            BuscarCommand.Execute(Texto);
        }
    }

    private void Borrar_Click(object sender, RoutedEventArgs e)
    {
        Texto = "";
        Caja.Focus();
    }
}
