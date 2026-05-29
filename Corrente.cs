using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace classe_abstrata
{
    public class Corrente : Conta
    {
       private double Tarifa {get; set;}
        public override void Creditar(double valor)
        {
            Saldo += valor;
        }
    }
}