using System;

namespace classe_abstrata
{
    public abstract class Conta
    {
        public double Saldo { get; set; }
        public abstract void Creditar(double valor);

        public virtual void ExibirSaldo()
        {
            Console.WriteLine("Exibir Saldo");
        }
    }
}