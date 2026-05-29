using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace classe_abstrata
{
    public class Nokia : Smartphone
    {
        public override void InstalarAplicativo(string nome)
        {
            Console.WriteLine($"O Nokia está instalando o aplicativo {nome} via loja Nokia Store.");
        }
    }
}