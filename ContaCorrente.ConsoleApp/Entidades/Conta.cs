using System;

namespace ContaCorrente.ConsoleApp.Entidades;

//Classe static centraliza atributos e métodos em comum
public class Conta
{
    public int id;
    public string titular;
    public decimal saldo;
    public decimal limiteDebito;

    public void Sacar(decimal valorSaque)
    {
        decimal limiteSaque = saldo + limiteDebito;

        if (valorSaque > limiteSaque)
        {
            Console.WriteLine("Não é possível fazer o saque. O limite foi ultrapassado!");
            Console.ReadLine();
            return;
        }

        saldo -= valorSaque;
        Console.WriteLine($"Saque no valor de R$ {valorSaque} realizado com sucesso!");
        Console.WriteLine("---------------------------------------------");
        Console.WriteLine($"Novo saldo da conta é de R$ {saldo}");
        Console.WriteLine("---------------------------------------------");
        Console.ReadLine();
    }

    public void Depositar(decimal valorDeposito)
    {
        saldo += valorDeposito;

        Console.WriteLine($"Depósito no valor de R$ {valorDeposito} realizado com sucesso!");
        Console.WriteLine("---------------------------------------------");
        Console.WriteLine($"Novo saldo da conta é de R$ {saldo}");
        Console.WriteLine("---------------------------------------------");
        Console.ReadLine();
    }

    public void Transferir(decimal valorTransferencia, Conta contaDestino)
    {
        decimal limiteSaque = saldo + limiteDebito;

        if (valorTransferencia > limiteSaque)
        {
            Console.WriteLine("Não é possível fazer o saque. O limite foi ultrapassado!");
            Console.ReadLine();
            return;
        }

        this.Sacar(valorTransferencia); //this = instância que está chamando o método
        contaDestino.Depositar(valorTransferencia);
    }
    public void VisualizarSaldo()
    {
        Console.WriteLine($"O saldo da conta de {titular} é de R$ {saldo}");
        Console.WriteLine("---------------------------------------------");
        Console.ReadLine();
    }
}
