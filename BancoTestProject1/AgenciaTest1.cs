using Microsoft.VisualStudio.TestTools.UnitTesting;
using Banco.Classes;

namespace BancoTestProject1
{
    [TestClass]
    public sealed class AgenciaTest1
    {
        [TestMethod]
        public void DeveCriarAgenciaComDadosCorretos()
        {
            var cliente = new Cliente(12312312344, "Gabriel Leopoldino", "07/03/2005", 2499999999);
            var conta = new Conta(1, cliente);
            var agencia = new Agencia(1, "Agência Central", conta);

            Assert.IsNotNull(agencia);
            Assert.AreEqual(1, GetPrivateField<int>(agencia, "_codigo"));
            Assert.AreEqual("Agência Central", GetPrivateField<string>(agencia, "_nome"));
            Assert.AreEqual(conta, GetPrivateField<Conta>(agencia, "_conta"));
        }

        private T GetPrivateField<T>(object obj, string fieldName)
        {
            var field = obj.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (T)field.GetValue(obj);
        }
    }
}
