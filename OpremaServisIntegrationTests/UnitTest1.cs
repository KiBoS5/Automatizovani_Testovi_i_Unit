using System;
using Xunit;
using Teretana.Servisi;

namespace integracioni_test;
public class OpremaServisIntegrationTests
{
    
    private readonly string _testConnectionString =
        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bvkib\source\repos\Teretana\Teretana\Baza\TeretanaDB.mdf;Integrated Security=True";

    [Fact]
    public void Dodaj_Izmeni_Obrisi_IntegracioniTest()
    {
        // Arrange
        var repo = new OpremaRepository(_testConnectionString);
        var servis = new OpremaServis(repo);

        // test zapis
        var now = DateTime.Now;
        bool dodato = servis.Dodaj(
            "TEST_OPREMA_INTEGRATION",
            "Opis test integracionog testa",
            "999",
            now,
            "1",
            "1");

        Assert.True(dodato, "Neuspešno dodavanje testa.");

        // hvatanje ID zadnjeg unosa
        string id = repo.DobaviPoslednjiId();
        Assert.False(string.IsNullOrEmpty(id), "Neuspešno dobavljanje poslednjeg ID-a.");

        // Izmeni zapis
        bool izmenjeno = servis.Izmeni(
            id,
            "TEST_OPREMA_IZMENJENO",
            "Izmenjen opis",
            "1000",
            now.AddDays(1),
            "2",
            "1");

        Assert.True(izmenjeno, "Neuspešna izmena zapisa.");

        // Obriši zapis
        bool obrisano = servis.Obrisi(id);
        Assert.True(obrisano, "Neuspešno brisanje zapisa.");
    }
}
