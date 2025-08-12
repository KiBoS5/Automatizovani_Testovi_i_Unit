using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teretana.Servisi
{
    public interface IOpremaRepository
    {

        bool Dodaj(string naziv, string opis, string maxTezina, DateTime datum, string kolicina, string lokacija);
        bool Izmeni(string id, string naziv, string opis, string maxTezina, DateTime datum, string kolicina, string lokacija);
        bool Obrisi(string id);
        DataTable VratiSve();
        string DobaviPoslednjiId();

    }
}
