using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace classe_abstrata
{
    public class Diretor : Pessoa
    {
        public override void Apresentar()
        {
           Console.WriteLine($"olá meu nome é {Nome} e tenho {Idade} anos");
        }
    }
}