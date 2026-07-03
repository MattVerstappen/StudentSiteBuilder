using System.Windows.Input;

namespace StudentSiteBuilder.App.ViewModels;

public class RelayCommand : ICommand
{
    private readonly Func<bool>? _canExecute;
    private readonly Action _execute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        return _canExecute?.Invoke() ?? true;
    }

    public void Execute(object? parameter)
    {
        _execute();
    }

    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}

/// <summary>An <see cref="ICommand"/> that receives a typed parameter from the binding.</summary>
public class RelayCommand<T> : ICommand
{
    private readonly Func<T?, bool>? _canExecute;
    private readonly Action<T?> _execute;

    public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        return _canExecute?.Invoke(Convert(parameter)) ?? true;
    }

    public void Execute(object? parameter)
    {
        _execute(Convert(parameter));
    }

    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    private static T? Convert(object? parameter)
    {
        return parameter is T typed ? typed : default;
    }
}
