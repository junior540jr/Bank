using Microsoft.VisualStudio.TestTools.UnitTesting;
using Banco.Classes;

namespace Banco.Tests
{
    [TestClass]
    public class AgenciaTests
    {
        [TestMethod]
        public void Deve_Criar_Agencia_Com_Dados_Corretos()
        {
            int codigoEsperado = 101;
            string nomeEsperado = "Agência Central";
            Conta contaEsperada = new Conta(123, "Fulano", 500.00m);

            Agencia agencia = new Agencia(codigoEsperado, nomeEsperado, contaEsperada);

            Assert.IsNotNull(agencia);
            
        }
    }

    public class Conta
    {
        public int Numero { get; }
        public string Titular { get; }
        public decimal Saldo { get; }

        public Conta(int numero, string titular, decimal saldo)
        {
            Numero = numero;
            Titular = titular;
            Saldo = saldo;
        }
    }
}
