using System.ComponentModel;
using System.Windows;
using ComponentesGC;

namespace ComandasBarra;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Carta_CantidadCambiada(object sender, RoutedPropertyChangedEventArgs<int> e)
    {
        var selector = (SelectorCantidad)e.OriginalSource;
        if (!selector.IsKeyboardFocusWithin) return; 
        var producto = (ProductoVM)selector.DataContext;
        var vm = (ComandaViewModel)DataContext;
        vm.Registrar(producto.Nombre, e.OldValue, e.NewValue);
    }

    private void NuevaComanda_Click(object sender, RoutedEventArgs e)
    {
        var vm = (ComandaViewModel)DataContext;
        vm.NuevaComanda();
        Comensales.Reiniciar();
    }

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        var vm = (ComandaViewModel)DataContext;
        vm.Guardar();
    }
}
