using GerenciamentoEscolar.Data;
using GerenciamentoEscolar.Models;
using MySqlConnector;

namespace GerenciamentoEscolar.Services;

public static class AlunoService
{
    public static List<Aluno> Listar() => AlunoRepositorio.ListarTodos();

    public static Resultado Salvar(Aluno aluno)
    {
        aluno.Matricula = aluno.Matricula.Trim();
        aluno.Nome = aluno.Nome.Trim();
        aluno.Email = aluno.Email.Trim();

        var erros = new List<string>();

        if (aluno.Nome == "")
            erros.Add("- Nome é obrigatório.");
        else if (!Validacao.NomePessoaValido(aluno.Nome))
            erros.Add("- Nome inválido: informe apenas letras, sem números ou caracteres especiais.");
        else if (aluno.Nome.Length > 120)
            erros.Add("- Nome deve ter no máximo 120 caracteres.");

        if (aluno.Matricula == "")
            erros.Add("- Matrícula é obrigatória.");
        else if (aluno.Matricula.Length > 20)
            erros.Add("- Matrícula deve ter no máximo 20 caracteres.");

        if (!Validacao.DataNascimentoValida(aluno.DataNascimento))
            erros.Add("- Data de nascimento inválida: não pode ser maior que a data atual nem anterior a 1900.");

        if (aluno.Email == "")
            erros.Add("- E-mail é obrigatório.");
        else if (!Validacao.EmailValido(aluno.Email))
            erros.Add("- Informe um e-mail válido (ex.: nome@dominio.com).");
        else if (aluno.Email.Length > 120)
            erros.Add("- E-mail deve ter no máximo 120 caracteres.");

        if (erros.Count > 0)
            return Resultado.Erro("Dados inválidos:\n" + string.Join("\n", erros));

        try
        {
            if (AlunoRepositorio.ExisteMatricula(aluno.Matricula, aluno.Id))
                return Resultado.Erro($"Já existe um aluno com a matrícula {aluno.Matricula}.");

            if (aluno.Id == 0)
            {
                AlunoRepositorio.Incluir(aluno);
                return Resultado.Ok("Aluno incluído com sucesso.");
            }

            AlunoRepositorio.Alterar(aluno);
            return Resultado.Ok("Aluno atualizado com sucesso.");
        }
        catch (MySqlException ex)
        {
            return Resultado.Erro("Erro ao acessar o banco de dados: " + ex.Message);
        }
    }

    public static Resultado Excluir(int id)
    {
        if (id <= 0)
            return Resultado.Erro("Selecione um aluno na tabela para excluir.");

        try
        {
            if (AlunoRepositorio.PossuiMatriculas(id))
                return Resultado.Erro("Não é possível excluir este aluno porque ele está matriculado em uma ou mais disciplinas. Remova as matrículas primeiro.");

            AlunoRepositorio.Excluir(id);
            return Resultado.Ok("Aluno excluído com sucesso.");
        }
        catch (MySqlException ex)
        {
            return Resultado.Erro("Erro ao acessar o banco de dados: " + ex.Message);
        }
    }
}