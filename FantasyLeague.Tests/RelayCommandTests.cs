using FantasyLeague.Core.ViewModels;
using Xunit;

namespace FantasyLeague.Tests
{
    public class RelayCommandTests
    {
        [Fact]
        public void CanExecute_VracaFalse_KadUslovNijeIspunjen()
        {
            var komanda = new RelayCommand(_ => { }, _ => false);
            Assert.False(komanda.CanExecute(null));
        }

        [Fact]
        public void Execute_PokrecеAkciju()
        {
            bool pokrenuto = false;
            var komanda = new RelayCommand(_ => pokrenuto = true);
            komanda.Execute(null);
            Assert.True(pokrenuto);
        }
    }
}