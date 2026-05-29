using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace classe_abstrata
{
    public class Moto : Veiculo
    {
        public override void Acelerar()
        {
            VelocidadeAtual = VelocidadeAtual + 10;
            Console.WriteLine($"sua velocidade agora é {VelocidadeAtual}");
        }

        public override void Frear()
        {
            
            VelocidadeAtual = VelocidadeAtual + 15;
            Console.WriteLine($"sua velocidade agora é {VelocidadeAtual}");
        }
    }
}