using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Banco.Classes
{
    public class Agencia
    {
        private int _codigo;
        private string _nome;
        private Conta _conta;

        public Agencia(int codigo, string nome, Conta conta)
        {
            _codigo = codigo;
            _nome = nome;
            _conta = conta;
        }

        public void ListarAgencias()
        {

        }

    }
}
