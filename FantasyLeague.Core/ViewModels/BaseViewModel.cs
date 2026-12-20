using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FantasyLeague.Core.ViewModels
{
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? ime = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(ime));
        }

        protected bool SetProperty<T>(ref T polje, T vrednost, [CallerMemberName] string? ime = null)
        {
            if (Equals(polje, vrednost)) return false;
            polje = vrednost;
            OnPropertyChanged(ime);
            return true;
        }

        public virtual void Aktiviraj() { }
    }
}