using ConsoleApp.InterfaceMoq;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject
{
    public class ProductServiceTests
    {
        [Fact]
        public void GetProductName_ReturnsProductName()
        {
            // Arrange (préparer les données en implémentant IProductRepository à la volée)
            var mockRepo = new Mock<IProductRepository>();
            var p = mockRepo.Setup(r => r.GetProductById(1))
                .Returns(new Product { Id = 1, Name = "Laptop" });

            ProductService service = new ProductService(mockRepo.Object);

            // Act (exécuter l'action à tester)
            var result = service.GetProductName(1);

            // Assert (vérifier le résultat)
            Assert.Equal("Laptop", result);
        }
    }
}
