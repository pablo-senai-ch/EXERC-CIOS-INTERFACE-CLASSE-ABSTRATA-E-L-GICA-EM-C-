////////////////////////// 2 //////////////

class Program
{
    static void Main()
    {
        Gerente g = new Gerente
        {
            Nome = "Carlos",
            SalarioBase = 5000
        };

        Desenvolvedor d = new Desenvolvedor
        {
            Nome = "Ana",
            SalarioBase = 4000
        };

        Estagiario e = new Estagiario
        {
            Nome = "Lucas",
            SalarioBase = 1500
        };

        g.ExibirRelatorio();
        d.ExibirRelatorio();
        e.ExibirRelatorio();
    }
}