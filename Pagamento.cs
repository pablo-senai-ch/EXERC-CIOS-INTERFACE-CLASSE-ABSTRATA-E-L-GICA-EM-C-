using System;

interface IPagamento
{
    void Pagar(double valor);
}

class CartaoCredito : IPagamento
{
    public void Pagar(double valor)
    {
        Console.WriteLine($"Pagamento de R${valor} no cartão.");
    }
}

class Pix : IPagamento
{
    public void Pagar(double valor)
    {
        Console.WriteLine($"Pagamento de R${valor} via PIX.");
    }
}

class Boleto : IPagamento
{
    public void Pagar(double valor)
    {
        Console.WriteLine($"Pagamento de R${valor} via boleto.");
    }
}

abstract class Pedido
{
    public int Numero { get; set; }
    public double ValorTotal { get; set; }

    public abstract void FinalizarPedido();
}

class PedidoOnline : Pedido
{
    public override void FinalizarPedido()
    {
        Console.WriteLine("Pedido online finalizado.");
    }
}

class PedidoLoja : Pedido
{
    public override void FinalizarPedido()
    {
        Console.WriteLine("Pedido da loja finalizado.");
    }
}

class Program
{
    static void Main()
    {
        PedidoOnline p1 = new PedidoOnline
        {
            Numero = 1,
            ValorTotal = 250
        };

        IPagamento pagamento = new Pix();

        pagamento.Pagar(p1.ValorTotal);
        p1.FinalizarPedido();
    }
}