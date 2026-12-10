using GerenciamentoEscolar.Data;
using GerenciamentoEscolar.Models;
using MySqlConnector;

namespace GerenciamentoEscolar.Services;

public static class ProfessorService
{
    public static List<Professor> Listar() => ProfessorRepositorio.ListarTodos();

    public static Resultado Salvar(Professor professor)
    {
        professor.IdentificacaoFuncional = professor.IdentificacaoFuncional.Trim();
        professor.Nome = professor.Nome.Trim();
        professor.Email = professor.Email.Trim();
        professor.AreaAtuacao = professor.AreaAtuacao.Trim();

        var erros = new List<string>();

        if (professor.Nome == "")
            erros.Add("- Nome é obrigatório.");
        else if (!Validacao.NomePessoaValido(professor.Nome))
            erros.Add("- Nome inválido: informe apenas letras, sem números ou caracteres especiais.");
        else if (professor.Nome.Length > 120)
            erros.Add("- Nome deve ter no máximo 120 caracteres.");

        if (professor.IdentificacaoFuncional == "")
            erros.Add("- Identificação funcional é obrigatória.");
        else if (professor.IdentificacaoFuncional.Length > 20)
            erros.Add("- Identificação funcional deve ter no máximo 20 caracteres.");

        if (professor.Email == "")
            erros.Add("- E-mail é obrigatório.");
        else if (!Validacao.EmailValido(professor.Email))
            erros.Add("- Informe um e-mail válido (ex.: nome@dominio.com).");
        else if (professor.Email.Length > 120)
            erros.Add("- E-mail deve ter no máximo 120 caracteres.");

        if (professor.AreaAtuacao == "")
            erros.Add("- Área de atuação é obrigatória.");
        else if (Validacao.ContemNumeros(professor.AreaAtuacao))
            erros.Add("- Área de atuação não pode conter números.");
        else if (professor.AreaAtuacao.Length > 80)
            erros.Add("- Área de atuação deve ter no máximo 80 caracteres.");

        if (erros.Count > 0)
            return Resultado.Erro("Dados inválidos:\n" + string.Join("\n", erros));

        try
        {
            if (ProfessorRepositorio.ExisteIdentificacao(professor.IdentificacaoFuncional, professor.Id))
                return Resultado.Erro($"Já existe um professor com a identificação funcional {professor.IdentificacaoFuncional}.");

            if (professor.Id == 0)
            {
                ProfessorRepositorio.Incluir(professor);
                return Resultado.Ok("Professor incluído com sucesso.");
            }

            ProfessorRepositorio.Alterar(professor);
            return Resultado.Ok("Professor atualizado com sucesso.");
        }
        catch (MySqlException ex)
        {
            return Resultado.Erro("Erro ao acessar o banco de dados: " + ex.Message);
        }
    }

    public static Resultado Excluir(int id)
    {
        if (id <= 0)
            return Resultado.Erro("Selecione um professor na tabela para excluir.");

        try
        {
            if (ProfessorRepositorio.PossuiVinculos(id))
                return Resultado.Erro("Não é possível excluir este professor porque ele está vinculado a uma ou mais disciplinas. Remova os vínculos primeiro.");

            ProfessorRepositorio.Excluir(id);
            return Resultado.Ok("Professor excluído com sucesso.");
        }
        catch (MySqlException ex)
        {
            return Resultado.Erro("Erro ao acessar o banco de dados: " + ex.Message);
        }
    }
}