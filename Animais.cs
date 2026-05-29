using System;

interface IComportamento
{
    void Comer();
    void Dormir();
}

abstract class Animal
{
    public string Nome { get; set; }
    public int Idade { get; set; }

    public abstract void EmitirSom();
}

class Cachorro : Animal, IComportamento
{
    public override void EmitirSom()
    {
        Console.WriteLine("Au au!");
    }

    public void Comer()
    {
        Console.WriteLine("Cachorro comendo.");
    }

    public void Dormir()
    {
        Console.WriteLine("Cachorro dormindo.");
    }
}

class Gato : Animal, IComportamento
{
    public override void EmitirSom()
    {
        Console.WriteLine("Miau!");
    }

    public void Comer()
    {
        Console.WriteLine("Gato comendo.");
    }

    public void Dormir()
    {
        Console.WriteLine("Gato dormindo.");
    }
}

class Vaca : Animal, IComportamento
{
    public override void EmitirSom()
    {
        Console.WriteLine("Muuu!");
    }

    public void Comer()
    {
        Console.WriteLine("Vaca comendo.");
    }

    public void Dormir()
    {
        Console.WriteLine("Vaca dormindo.");
    }
}