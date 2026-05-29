using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace classe_abstrata
{
    public class iPhone : Smartphone
    {
        public override void InstalarAplicativo(string nome)
        {
            Console.WriteLine($"O iPhone está instalando o aplicativo {nome} via loja  App store.");
        }
    }
}