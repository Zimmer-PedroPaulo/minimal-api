using MinimalApi.Dominio.Entidades;
using MinimalApi.Dominio.Enuns;

namespace Testes.Dominio.Entidades
{
    [TestClass]
    public class AdministradorTestes
    {
        [TestMethod]
        public void TestarPropriedadesDoAdministrador()
        {
            // Arrange
            var administrador = new Administrador
            {
                Id = 1,
                Email = "teste@teste.com",
                Senha = "senha123",
                Perfil = "Administrador"
            };

            // Act
            _ = administrador.ToString();

            // Assert
            Assert.AreEqual(1, administrador.Id);
            Assert.AreEqual("teste@teste.com", administrador.Email);
            Assert.AreEqual("senha123", administrador.Senha);
            Assert.AreEqual("Administrador", administrador.Perfil);
        }
    }
}
