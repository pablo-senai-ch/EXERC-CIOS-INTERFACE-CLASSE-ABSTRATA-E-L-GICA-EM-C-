using System;

interface IHabilidadeEspecial
{
    void UsarHabilidade();
}

abstract class Personagem
{
    public string Nome { get; set; }
    public int Vida { get; set; }
    public int Ataque { get; set; }

    public abstract void Atacar();
}

class Guerreiro : Personagem, IHabilidadeEspecial
{
    public override void Atacar()
    {
        Console.WriteLine("Ataque físico!");
    }

    public void UsarHabilidade()
    {
        Console.WriteLine("Golpe mortal!");
    }
}

class Mago : Personagem, IHabilidadeEspecial
{
    public override void Atacar()
    {
        Console.WriteLine("Lançando magia!");
    }

    public void UsarHabilidade()
    {
        Console.WriteLine("Bola de fogo!");
    }
}

class Arqueiro : Personagem, IHabilidadeEspecial
{
    public override void Atacar()
    {
        Console.WriteLine("Ataque à distância!");
    }

    public void UsarHabilidade()
    {
        Console.WriteLine("Chuva de flechas!");
    }
}