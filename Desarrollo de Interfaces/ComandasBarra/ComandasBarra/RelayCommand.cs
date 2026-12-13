using System.Windows.Input;

namespace ComandasBarra;

public class RelayCommand : ICommand
{
    private Action<object?> ejecuta;

    public RelayCommand(Action<object?> ejecutar)
    {
        ejecuta = ejecutar;
    }

    public event EventHandler? CanExecuteChanged { add { } remove { } }

    public bool CanExecute(object? parametro)
    {
        return true;
    }

    public void Execute(object? parametro)
    {
        ejecuta(parametro);
    }
}
