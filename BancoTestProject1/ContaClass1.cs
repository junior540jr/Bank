using Microsoft.VisualStudio.TestTools.UnitTesting;
using Banco.Classes;

namespace BancoTestProject1
{
    [TestClass]
    public sealed class ContaTest1
    {
        [TestMethod]
        public void DeveCriarContaComClienteCorreto()
        {
            var cliente = new Cliente(12312312344, "Gabriel Leopoldino", "07/03/2005", 2499999999);
            var conta = new Conta(1, cliente);

            Assert.IsNotNull(conta);
            Assert.AreEqual(1, GetPrivateField<int>(conta, "_numeroConta"));
            Assert.AreEqual(cliente, GetPrivateField<Cliente>(conta, "_cliente"));
            Assert.AreEqual(0, GetPrivateField<double>(conta, "_saldo"));
        }

        [TestMethod]
        public void DepositarAumentaSaldo()
        {
            var cliente = new Cliente(12312312344, "Gabriel Leopoldino", "07/03/2005", 2499999999);
            var conta = new Conta(1, cliente);

            conta.Depositar(500);

            Assert.AreEqual(500, GetPrivateField<double>(conta, "_saldo"));
        }

        [TestMethod]
        public void SacarDiminuiSaldo()
        {
            var cliente = new Cliente(12312312344, "Gabriel Leopoldino", "07/03/2005", 2499999999);
            var conta = new Conta(1, cliente);

            conta.Depositar(500);
            conta.Sacar(200);

            Assert.AreEqual(300, GetPrivateField<double>(conta, "_saldo"));
        }

        private T GetPrivateField<T>(object obj, string fieldName)
        {
            var field = obj.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (T)field.GetValue(obj);
        }
    }
}
