using System.Collections.Generic;
using FantasyLeague.Core.Models;

namespace FantasyLeague.Core.Services
{
    public interface ITabelaServis
    {
        Liga VratiPodrazumevanuLigu();

        int BrojZavrsenihKola();

        List<RedTabele> VratiTabelu(int ligaId);
        List<StavkaBodova> VratiBodoveTima(int timId);

        void PromeniSistemBodovanja(int ligaId, TipBodovanja tip);
    }
}