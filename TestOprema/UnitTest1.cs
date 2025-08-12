using Moq;
using Teretana.Servisi;

namespace TestOprema
{
    public class UnitTest1
    {
        [Fact]
        public void Dodaj_ValidniPodaci_VracaTrue()
        {
            var mock = new Mock<IOpremaRepository>();
            mock.Setup(r => r.Dodaj(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);

            var servis = new OpremaServis(mock.Object);

            var rezultat = servis.Dodaj("Teg", "Opis", "100", DateTime.Today, "5", "1");

            Assert.True(rezultat);
            mock.Verify(r => r.Dodaj("Teg", "Opis", "100", DateTime.Today, "5", "1"), Times.Once);
        }

        [Fact]
        public void IzmeniOpremu_PostojiOprema_VracaTrue()
        {
            // Arrange
            var mockRepo = new Mock<IOpremaRepository>();
            mockRepo
                .Setup(r => r.Izmeni(
                    "1",
                    "Nova klupa",
                    "Za bench press",
                    "150",
                    new DateTime(2024, 5, 1),
                    "3",
                    "2"))
                .Returns(true);

            var servis = new OpremaServis(mockRepo.Object);

            // Act
            var rezultat = servis.Izmeni(
                "1",
                "Nova klupa",
                "Za bench press",
                "150",
                new DateTime(2024, 5, 1),
                "3",
                "2");

            // Assert
            Assert.True(rezultat);
            mockRepo.Verify(r => r.Izmeni(
                "1",
                "Nova klupa",
                "Za bench press",
                "150",
                new DateTime(2024, 5, 1),
                "3",
                "2"), Times.Once);
        }

        [Fact]
        public void ObrisiOpremu_PostojiOprema_VracaTrue()
        {
            // Arrange
            var mockRepo = new Mock<IOpremaRepository>();
            mockRepo
                .Setup(r => r.Obrisi("3"))
                .Returns(true);

            var servis = new OpremaServis(mockRepo.Object);

            // Act
            var rezultat = servis.Obrisi("3");

            // Assert
            Assert.True(rezultat);
            mockRepo.Verify(r => r.Obrisi("3"), Times.Once);
        }

    }
}