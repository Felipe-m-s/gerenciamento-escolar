using System.Net.Mail;

namespace GerenciamentoEscolar.Services;

public static class Validacao
{
    public static bool NomePessoaValido(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            return false;

        // Permite apenas letras, espaços, hífen e apóstrofo
        return nome.All(c => char.IsLetter(c) || c == ' ' || c == '-' || c == '\'');
    }

    public static bool ContemNumeros(string texto) =>
        texto.Any(char.IsDigit);

    public static bool EmailValido(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var addr = new MailAddress(email);
            if (addr.Address != email)
                return false;

            // Garante que o domínio tenha pelo menos um ponto (ex.: evita "aluno@gmail")
            int indiceArroba = email.IndexOf('@');
            if (indiceArroba <= 0)
                return false;

            string dominio = email[(indiceArroba + 1)..];
            return dominio.Contains('.') && !dominio.StartsWith('.') && !dominio.EndsWith('.');
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public static bool DataNascimentoValida(DateTime data) =>
        data.Date <= DateTime.Today && data.Year >= 1900;
}