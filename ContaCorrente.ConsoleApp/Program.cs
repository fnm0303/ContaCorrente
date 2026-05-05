
using ContaCorrente.ConsoleApp.Entidades;

Conta contaFelipe = new Conta();
contaFelipe.id = 1;
contaFelipe.titular = "Felipe Neto";
contaFelipe.saldo = 500;
contaFelipe.limiteDebito = 400;

Conta contaMarilia = new Conta();
contaMarilia.id = 2;
contaMarilia.titular = "Marília Marion";
contaMarilia.saldo = 800;
contaMarilia.limiteDebito = 500;

while (true)
{
    Console.Clear();
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine($"Conta Corrente");
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine("1 - Saque");
    Console.WriteLine("2 - Depósito");
    Console.WriteLine("3 - Transferência");
    Console.WriteLine("4 - Consulta de Saldo");
    Console.WriteLine("S - Sair");
    Console.WriteLine("---------------------------------------------");
    Console.Write("> ");
    string? opcaoMenu = Console.ReadLine();
    Console.WriteLine("---------------------------------------------");

    if (opcaoMenu?.ToUpper() == "S")
        break;

    if (opcaoMenu == "1")
    {
        Console.Write("Digite o valor do saque R$: ");
        decimal valorSaque = Convert.ToDecimal(Console.ReadLine());

        contaFelipe.Sacar(valorSaque);
    }
    else if (opcaoMenu == "2")
    {
        Console.Write("Digite o valor do depósito R$: ");
        decimal valorDeposito = Convert.ToDecimal(Console.ReadLine());

        contaFelipe.Depositar(valorDeposito);
    }
    else if (opcaoMenu == "3")
    {
        Console.Write("Digite o valor que deseja transferir R$: ");
        decimal valorTransferencia = Convert.ToDecimal(Console.ReadLine());

        contaFelipe.Transferir(valorTransferencia, contaMarilia);
    }
    else if (opcaoMenu == "4")
    {
        contaFelipe.VisualizarSaldo();
    }
}
