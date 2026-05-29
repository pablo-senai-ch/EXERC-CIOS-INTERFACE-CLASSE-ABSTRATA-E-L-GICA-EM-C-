using System;
using System.Collections.Generic;

interface ILocalizacao
{
    void AtualizarLocalizacao();
}

abstract class VeiculoAplicativo
{
    public string Placa { get; set; }
    public string Modelo { get; set; }
    public double QuilometrosRodados { get; set; }

    public abstract double CalcularCorrida(double km);
}

class CarroUber : VeiculoAplicativo, ILocalizacao
{
    public override double CalcularCorrida(double km)
    {
        return km * 2.5;
    }

    public void AtualizarLocalizacao()
    {
        Console.WriteLine("Localização do carro atualizada.");
    }
}

class MotoUber : VeiculoAplicativo, ILocalizacao
{
    public override double CalcularCorrida(double km)
    {
        return km * 1.5;
    }

    public void AtualizarLocalizacao()
    {
        Console.WriteLine("Localização da moto atualizada.");
    }
}