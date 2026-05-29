using System;

interface IAutenticacao
{
    bool Login(string usuario, string senha);
}

abstract class PessoaSistema
{
    public string Nome { get; set; }
    public string Email { get; set; }

    public abstract void ExibirPermissao();
}

class Admin : PessoaSistema, IAutenticacao
{
    public bool Login(string usuario, string senha)
    {
        return usuario == "admin" && senha == "123";
    }

    public override void ExibirPermissao()
    {
        Console.WriteLine("Acesso total.");
    }
}

class UsuarioComum : PessoaSistema, IAutenticacao
{
    public bool Login(string usuario, string senha)
    {
        return usuario == "user" && senha == "123";
    }

    public override void ExibirPermissao()
    {
        Console.WriteLine("Acesso limitado.");
    }
}