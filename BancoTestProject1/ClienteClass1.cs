using Microsoft.VisualStudio.TestTools.UnitTesting;
using Banco.Classes;

namespace BancoTestProject1
{
    [TestClass]
    public sealed class ClienteTest1
    {
        [TestMethod]
        public void DeveCriarClienteComDadosCorretos()
        {
            long cpf = 12312312344;
            string nome = "Gabriel Leopoldino";
            string dtNascimento = "07/03/2005";
            long telefone = 2499999999;

            var cliente = new Cliente(cpf, nome, dtNascimento, telefone);

            Assert.IsNotNull(cliente);
            Assert.AreEqual(cpf, GetPrivateField<long>(cliente, "_cpf"));
            Assert.AreEqual(nome, GetPrivateField<string>(cliente, "_nome"));
            Assert.AreEqual(dtNascimento, GetPrivateField<string>(cliente, "_dtnascimento"));
            Assert.AreEqual(telefone, GetPrivateField<long>(cliente, "_telefone"));
        }

        private T GetPrivateField<T>(object obj, string fieldName)
        {
            var field = obj.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (T)field.GetValue(obj);
        }
    }
}
