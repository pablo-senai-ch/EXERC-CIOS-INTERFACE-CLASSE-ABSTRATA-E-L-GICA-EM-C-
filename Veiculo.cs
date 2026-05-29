using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace classe_abstrata
{
    public abstract class Veiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int VelocidadeAtual { get; set; }
        public abstract void Acelerar();

        public abstract void Frear();
    }

    
        
}