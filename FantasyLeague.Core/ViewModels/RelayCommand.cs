using System;
using System.Windows.Input;

namespace FantasyLeague.Core.ViewModels
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _izvrsi;
        private readonly Func<object?, bool>? _mozeLi;

        public RelayCommand(Action<object?> izvrsi, Func<object?, bool>? mozeLi = null)
        {
            _izvrsi = izvrsi;
            _mozeLi = mozeLi;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parametar) => _mozeLi == null || _mozeLi(parametar);

        public void Execute(object? parametar) => _izvrsi(parametar);

        public void OsveziMozeLi() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}