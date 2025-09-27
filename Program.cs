using System;

class Program
{
    static decimal saldo = 10000.00m;

    static void Main()
    {
        Console.WriteLine("\t Caixa Eletrônico \n");
        Console.WriteLine("\t 1.Consulta saldo\n");
        Console.WriteLine("\t 2.Digite o valor que deseja sacar\n");
        Console.WriteLine("\t 3.Digite o valor que deseja fazer o depósito:\n");

        string opcao = Console.ReadLine();

        Console.WriteLine("\t Opção selecionada: " + opcao);

        switch (opcao)
        {
            case "1":
                Console.WriteLine($"\t Seu saldo é de: R$ {saldo:F2}");
                break;
            case "2":
                Console.WriteLine("\t Digite o valor do saque:");
                string valorSaque = Console.ReadLine();
                ProcessarSaque(valorSaque);
                break;
            case "3":
                Console.WriteLine("\t Digite o valor do depósito:");
                string valorDeposito = Console.ReadLine();
                ProcessarDeposito(valorDeposito);
                break;
            default:
                Console.WriteLine("\t Opção inválida.");
                break;
        }

        Console.WriteLine("\t Obrigado por usar nosso sistema!");
        Console.WriteLine("\t Volte sempre!");
        Console.ReadKey();
    }

    static void ProcessarSaque(string valor)
    {
        if (decimal.TryParse(valor, out decimal valorSaque) && valorSaque > 0)
        {
            if (valorSaque <= saldo)
            {
                saldo -= valorSaque;
                Console.WriteLine($"\t Valor sacado com sucesso! Novo saldo: R$ {saldo:F2}");
            }
            else
            {
                Console.WriteLine("\t Saldo insuficiente.");
            }
        }
        else
        {
            Console.WriteLine("\t Valor inválido para saque.");
        }
    }

    static void ProcessarDeposito(string valor)
    {
        if (decimal.TryParse(valor, out decimal valorDeposito) && valorDeposito > 0)
        {
            saldo += valorDeposito;
            Console.WriteLine($"\t Valor depositado com sucesso! Novo saldo: R$ {saldo:F2}");
        }
        else
        {
            Console.WriteLine("\t Valor inválido para depósito.");
        }
    }
}