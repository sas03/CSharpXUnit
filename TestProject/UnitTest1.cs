using ConsoleApp;
using System.Security.AccessControl;

namespace TestProject
{
    // la classe de testunitaire peut implémenter IDisposable(avec méthode Dispose()) si tu veux libérer des ressources(fermer une connexion, nettoyer un fichier, etc)
    // Dans ce cas, l'instance de la classe contenant les méthodes doit être initialisée dans le constructeur de la classe de test pour faire les appels et la libérer dans la méthode Dispose au moment venu
    public class UnitTest1
    {
        [Fact]
        public void Addition_DeuxNombres_RetourneSomme()
        {
            // Arrange (préparer les données)
            Calcul calc = new Calcul();

            // Act (exécuter l'action à tester)
            int resultat = calc.Addition(4, 2);
            // Assert (vérifier le résultat)

            Assert.Equal(6, resultat);
        }

        [Theory]
        [InlineData(1, 3, 4)]
        [InlineData(-1, 4, 3)]
        public void Addition_DeuxNombres_SommeAttendue(int x, int y, int z)
        {
            // Arrange (préparer les données)
            Calcul calc = new Calcul();

            // Act (exécuter l'action à tester)
            int resultat = calc.Addition(x, y);

            // Assert (vérifier le résultat)
            Assert.Equal(z, resultat);
        }
    }
}