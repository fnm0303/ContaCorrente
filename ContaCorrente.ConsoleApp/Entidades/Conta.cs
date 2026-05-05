using System;

namespace ContaCorrente.ConsoleApp.Entidades;

//Classe static centraliza atributos e métodos em comum
public static class Conta
{
    public static int id = 1;
    public static decimal saldo = 1200;
    public static decimal limiteDebito = 800;

    public static void Sacar(decimal valorSaque)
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

    public static void Depositar(decimal valorDeposito)
    {
        saldo += valorDeposito;

        Console.WriteLine($"Depósito no valor de R$ {valorDeposito} realizado com sucesso!");
        Console.WriteLine("---------------------------------------------");
        Console.WriteLine($"Novo saldo da conta é de R$ {saldo}");
        Console.WriteLine("---------------------------------------------");
        Console.ReadLine();
    }

    public static void VisualizarSaldo()
    {
        Console.WriteLine($"O saldo da conta é de R$ {saldo}");
        Console.WriteLine("---------------------------------------------");
        Console.ReadLine();
    }
}
