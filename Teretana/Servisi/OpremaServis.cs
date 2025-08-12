using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teretana.Servisi
{
    public class OpremaServis
    {
        private readonly IOpremaRepository _repo;

        public OpremaServis(IOpremaRepository repo)
        {
            _repo = repo;
        }

        public bool Dodaj(string naziv, string opis, string max, DateTime datum, string kolicina, string lokacija)
            => _repo.Dodaj(naziv, opis, max, datum, kolicina, lokacija);

        public bool Izmeni(string id, string naziv, string opis, string max, DateTime datum, string kolicina, string lokacija)
            => _repo.Izmeni(id, naziv, opis, max, datum, kolicina, lokacija);

        public bool Obrisi(string id)
            => _repo.Obrisi(id);

        public DataTable VratiSve()
            => _repo.VratiSve();

        public string DobaviPoslednjiId() => _repo.DobaviPoslednjiId();
    }

}


