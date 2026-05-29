using System;

interface INotificacao
{
    void EnviarMensagem(string mensagem);
}

class Email : INotificacao
{
    public void EnviarMensagem(string mensagem)
    {
        Console.WriteLine($"Email enviado: {mensagem}");
    }
}

class SMS : INotificacao
{
    public void EnviarMensagem(string mensagem)
    {
        Console.WriteLine($"SMS enviado: {mensagem}");
    }
}

class WhatsApp : INotificacao
{
    public void EnviarMensagem(string mensagem)
    {
        Console.WriteLine($"WhatsApp enviado: {mensagem}");
    }
}