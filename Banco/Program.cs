using Banco.Classes;

Cliente cliente01 = new Cliente(12312312344,"Gabriel Leopoldino", "07/03/2005", 2499999999);
Cliente cliente02 = new Cliente(22233344412, "Maria Eduarda", "01/11/2002", 2488888888);
Cliente cliente03 = new Cliente(34534534566, "José Rubens", "28/09/1999", 2185248745);

Conta conta01 = new Conta(001, cliente01); 
Conta conta02 = new Conta(002, cliente02);
Conta conta03 = new Conta(003, cliente03);


Console.WriteLine("Bem-vindo ao Banco");
Console.WriteLine("Escolha uma opção:");
Console.WriteLine("1 - Criar conta \n2 - Para Sair");
int opcao = Convert.ToInt32(Console.ReadLine());

switch (opcao)
{
    case 1:
        Console.WriteLine("CPF:");
        long cpf = Convert.ToInt64(Console.ReadLine());
        Console.WriteLine("Nome:");
        string nome = Console.ReadLine();
        Console.WriteLine("Data de Nascimento:");
        string dt_nascimento = Console.ReadLine();
        Console.WriteLine("Telefone:");
        long telefone = Convert.ToInt64(Console.ReadLine());

        Cliente cliente04 = new Cliente(cpf, nome, dt_nascimento, telefone);
        Conta conta04 = new Conta(004, cliente04);

        Console.WriteLine("Perfil Criado Com Sucesso!");
        

        Console.WriteLine("Escolha uma opção:");
        Console.WriteLine("1 - Ver Perfil \n2 - Depositar \n3 - Sacar \n4 - Ver Saldo");
        int opcao1 = Convert.ToInt32(Console.ReadLine());

        switch (opcao1)
        {
            case 1:
                cliente04.VerPerfil();
                break;

            case 2:
                Console.WriteLine("Informe o valor do depósito:");
                double valorDeposito = Convert.ToInt32(Console.ReadLine());
                conta04.Depositar(valorDeposito);
                break;

            case 3:
                Console.WriteLine("Informe o valor do saque:");
                double valorSaque = Convert.ToInt32(Console.ReadLine());
                conta04.Depositar(valorSaque);
                break;

            case 4:
                conta04.ConsultaSaldo();
                break;
        }

        break;
    case 2:
        Console.WriteLine("Obrigado");
        break;
}