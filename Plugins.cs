using System;
using System.Collections.Generic;

interface IPlugin
{
    void Executar();
    void Encerrar();
}

class PluginAudio : IPlugin
{
    public void Executar()
    {
        Console.WriteLine("Plugin de áudio executando.");
    }

    public void Encerrar()
    {
        Console.WriteLine("Plugin de áudio encerrado.");
    }
}

class PluginVideo : IPlugin
{
    public void Executar()
    {
        Console.WriteLine("Plugin de vídeo executando.");
    }

    public void Encerrar()
    {
        Console.WriteLine("Plugin de vídeo encerrado.");
    }
}

class PluginSeguranca : IPlugin
{
    public void Executar()
    {
        Console.WriteLine("Plugin de segurança executando.");
    }

    public void Encerrar()
    {
        Console.WriteLine("Plugin de segurança encerrado.");
    }
}

class Sistema
{
    private List<IPlugin> plugins = new List<IPlugin>();

    public void AdicionarPlugin(IPlugin plugin)
    {
        plugins.Add(plugin);
    }

    public void ExecutarTodos()
    {
        foreach (IPlugin plugin in plugins)
        {
            plugin.Executar();
        }
    }

    public void EncerrarTodos()
    {
        foreach (IPlugin plugin in plugins)
        {
            plugin.Encerrar();
        }
    }
}

class Program
{
    static void Main()
    {
        Sistema sistema = new Sistema();

        sistema.AdicionarPlugin(new PluginAudio());
        sistema.AdicionarPlugin(new PluginVideo());
        sistema.AdicionarPlugin(new PluginSeguranca());

        sistema.ExecutarTodos();

        Console.WriteLine();

        sistema.EncerrarTodos();
    }
}