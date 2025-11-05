using Microsoft.VisualStudio.TestTools.UnitTesting;
using Banco.Classes;

namespace BancoTestProject1
{
    [TestClass]
    public sealed class ProgramaTest1
    {
        [TestMethod]
        public void DeveCriarClienteERealizarOperacoesNaConta()
        {
            var cliente01 = new Cliente(12312312344, "Gabriel Leopoldino", "07/03/2005", 2499999999);
            var cliente02 = new Cliente(22233344412, "Maria Eduarda", "01/11/2002", 2488888888);
            var cliente03 = new Cliente(34534534566, "José Rubens", "28/09/1999", 2185248745);

            var conta01 = new Conta(1, cliente01);
            var conta02 = new Conta(2, cliente02);
            var conta03 = new Conta(3, cliente03);

            var cliente04 = new Cliente(44455566677, "Novo Cliente", "15/08/2000", 2199999999);
            var conta04 = new Conta(4, cliente04);

            conta04.Depositar(1000);
            Assert.AreEqual(1000, GetPrivateField<double>(conta04, "_saldo"));

            conta04.Sacar(300);
            Assert.AreEqual(700, GetPrivateField<double>(conta04, "_saldo"));
        }

        private T GetPrivateField<T>(object obj, string fieldName)
        {
            var field = obj.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (T)field.GetValue(obj);
        }
    }
}
