namespace GerenciamentoEscolar.Services;

// Retorno padrão dos services: se deu certo e a mensagem para mostrar ao usuário.
public class Resultado
{
    public bool Sucesso { get; }
    public string Mensagem { get; }

    Resultado(bool sucesso, string mensagem)
    {
        Sucesso = sucesso;
        Mensagem = mensagem;
    }

    public static Resultado Ok(string mensagem) => new(true, mensagem);
    public static Resultado Erro(string mensagem) => new(false, mensagem);
}