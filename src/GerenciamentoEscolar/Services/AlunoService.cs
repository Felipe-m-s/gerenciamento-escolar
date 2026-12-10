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
        if (aluno.Nome == "") erros.Add("- Nome é obrigatório.");
        if (aluno.Matricula == "") erros.Add("- Matrícula é obrigatória.");
        if (aluno.Email == "") erros.Add("- E-mail é obrigatório.");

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