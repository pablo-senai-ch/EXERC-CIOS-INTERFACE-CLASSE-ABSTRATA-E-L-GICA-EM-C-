using System;
using System.Collections.Generic;

interface IDesenho
{
    void Desenhar();
}

abstract class Forma
{
    public abstract double CalcularArea();
}

class Quadrado : Forma, IDesenho
{
    public double Lado { get; set; }

    public override double CalcularArea()
    {
        return Lado * Lado;
    }

    public void Desenhar()
    {
        Console.WriteLine("Desenhando quadrado.");
    }
}

class Retangulo : Forma, IDesenho
{
    public double Base { get; set; }
    public double Altura { get; set; }

    public override double CalcularArea()
    {
        return Base * Altura;
    }

    public void Desenhar()
    {
        Console.WriteLine("Desenhando retângulo.");
    }
}

class Circulo : Forma, IDesenho
{
    public double Raio { get; set; }

    public override double CalcularArea()
    {
        return Math.PI * Raio * Raio;
    }

    public void Desenhar()
    {
        Console.WriteLine("Desenhando círculo.");
    }
}

class Program
{
    static void Main()
    {
        List<Forma> formas = new List<Forma>();

        formas.Add(new Quadrado { Lado = 4 });
        formas.Add(new Retangulo { Base = 5, Altura = 3 });
        formas.Add(new Circulo { Raio = 2 });

        double total = 0;
        double maior = 0;

        foreach (Forma forma in formas)
        {
            double area = forma.CalcularArea();
            total += area;

            if (area > maior)
                maior = area;
        }

        Console.WriteLine($"Área total: {total}");
        Console.WriteLine($"Maior área: {maior}");
    }
}