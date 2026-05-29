using System;

interface ITransferencia
{
    void Transferir(Conta destino, double valor);
}

abstract class Conta
{
    public int Numero { get; set; }
    public double Saldo { get; set; }

    public void Depositar(double valor)
    {
        Saldo += valor;
    }

    public void Sacar(double valor)
    {
        if (valor <= Saldo)
            Saldo -= valor;
        else
            Console.WriteLine("Saldo insuficiente.");
    }

    public abstract double CalcularTaxa();
}

class ContaCorrente : Conta, ITransferencia
{
    public override double CalcularTaxa()
    {
        return 20;
    }

    public void Transferir(Conta destino, double valor)
    {
        Sacar(valor);
        destino.Depositar(valor);
    }
}

class ContaPoupanca : Conta, ITransferencia
{
    public override double CalcularTaxa()
    {
        return 10;
    }

    public void Transferir(Conta destino, double valor)
    {
        Sacar(valor);
        destino.Depositar(valor);
    }
}