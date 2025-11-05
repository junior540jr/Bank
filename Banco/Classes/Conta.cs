using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco.Classes
{
    public class Conta
    {
        private int _numeroConta;
        private double _saldo;
        private Cliente _cliente;

        public Conta(int numeroConta, Cliente cliente)
        {
            _numeroConta = numeroConta;
            _cliente = cliente;
        }
        public void Depositar(double valor)
        {
            _saldo += valor;
            Console.WriteLine($"Saldo: {_saldo}");
        }
        public void Sacar(double valor)
        {
            _saldo -= valor;
            Console.WriteLine($"Saldo: {_saldo}");
        }
        public void ConsultaSaldo()
        {
            Console.WriteLine($"Saldo Atual: {_saldo}");
        }

    }
}
