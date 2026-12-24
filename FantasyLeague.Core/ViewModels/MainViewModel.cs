using System;
using System.Collections.ObjectModel;
using FantasyLeague.Core.Services;

namespace FantasyLeague.Core.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly ISesija _sesija;

        public event Action? OdjavaZatrazena;

        public MainViewModel(ISesija sesija, PocetnaViewModel pocetna, IgraciViewModel igraci, MojTimViewModel mojTim,
                             TabelaViewModel tabela, KolaViewModel kola, UvozIzvozViewModel uvozIzvoz)
        {
            _sesija = sesija;

            Meni = new ObservableCollection<StavkaMenija>
            {
                new StavkaMenija("Početna", pocetna),
                new StavkaMenija("Igrači", igraci),
                new StavkaMenija("Moj tim", mojTim),
                new StavkaMenija("Tabela lige", tabela),
            };

            if (_sesija.JeAdmin)
            {
                Meni.Add(new StavkaMenija("Kola i učinak", kola));
                Meni.Add(new StavkaMenija("Uvoz i izvoz", uvozIzvoz));
            }

            OdjavaCommand = new RelayCommand(_ => Odjavi());

            IzabranaStavka = Meni[0];
        }

        public ObservableCollection<StavkaMenija> Meni { get; }

        private StavkaMenija? _izabranaStavka;
        public StavkaMenija? IzabranaStavka
        {
            get => _izabranaStavka;
            set
            {
                if (SetProperty(ref _izabranaStavka, value) && value != null)
                {
                    value.Ekran.Aktiviraj();      
                    TrenutniEkran = value.Ekran;
                }
            }
        }

        private BaseViewModel? _trenutniEkran;
        public BaseViewModel? TrenutniEkran
        {
            get => _trenutniEkran;
            private set => SetProperty(ref _trenutniEkran, value);
        }

        public string KorisnickoIme => _sesija.TrenutniKorisnik?.KorisnickoIme ?? string.Empty;

        public string Uloga => _sesija.JeAdmin ? "Administrator" : "Menadžer";

        public RelayCommand OdjavaCommand { get; }

        private void Odjavi()
        {
            _sesija.Odjavi();
            OdjavaZatrazena?.Invoke();
        }
    }
}