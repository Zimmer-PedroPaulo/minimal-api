using MinimalApi.Dominio.Entidades;

namespace Testes.Dominio.Entidades
{
    [TestClass]
    public class VeiculosTestes
    {
        [TestMethod]
        public void TestarPropriedadesDoVeiculo()
        {
            // Arrange
            var veiculo = new Veiculo
            {
                Id = 1,
                Nome = "Corolla",
                Marca = "Toyota",
                Ano = 2020
            };

            // Act
            var resultado = veiculo.ToString();

            // Assert
            Assert.AreEqual(1, veiculo.Id);
            Assert.AreEqual("Corolla", veiculo.Nome);
            Assert.AreEqual("Toyota", veiculo.Marca);
            Assert.AreEqual(2020, veiculo.Ano);
        }
    }
}
