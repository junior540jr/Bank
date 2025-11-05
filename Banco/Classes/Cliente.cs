using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco.Classes
{
    public class Cliente
    {
        private long _cpf;
        private string _nome;
        private string _dtnascimento;
        private long _telefone;

        public Cliente(long cpf, string nome, string dataNascimento, long telefone)
        {
            _cpf = cpf;
            _nome = nome;
            _dtnascimento = dataNascimento;
            _telefone = telefone;
        }
        public void VerPerfil()
        {
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Perfil:");
            Console.WriteLine($"Nome: {_nome}");
            Console.WriteLine($"CPF: {_cpf}");
            Console.WriteLine($"Data de Nascimento: {_dtnascimento}");
            Console.WriteLine($"Telefone: {_telefone}");
        }
    }
}
