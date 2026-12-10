using GerenciamentoEscolar.Data;
using GerenciamentoEscolar.Models;
using MySqlConnector;

namespace GerenciamentoEscolar.Services;

public static class DisciplinaService
{
    public static List<Disciplina> Listar() => DisciplinaRepositorio.ListarTodos();

    public static Resultado Salvar(Disciplina disciplina)
    {
        disciplina.Codigo = disciplina.Codigo.Trim();
        disciplina.Nome = disciplina.Nome.Trim();

        var erros = new List<string>();

        if (disciplina.Codigo == "")
            erros.Add("- Código é obrigatório.");
        else if (disciplina.Codigo.Length > 20)
            erros.Add("- Código deve ter no máximo 20 caracteres.");

        if (disciplina.Nome == "")
            erros.Add("- Nome é obrigatório.");
        else if (disciplina.Nome.All(char.IsDigit))
            erros.Add("- Nome da disciplina não pode conter apenas números.");
        else if (disciplina.Nome.Length > 120)
            erros.Add("- Nome deve ter no máximo 120 caracteres.");

        if (disciplina.CargaHoraria < 0)
            erros.Add("- Carga horária não pode ser negativa.");

        if (erros.Count > 0)
            return Resultado.Erro("Dados inválidos:\n" + string.Join("\n", erros));

        try
        {
            if (DisciplinaRepositorio.ExisteCodigo(disciplina.Codigo, disciplina.Id))
                return Resultado.Erro($"Já existe uma disciplina com o código {disciplina.Codigo}.");

            if (disciplina.Id == 0)
            {
                DisciplinaRepositorio.Incluir(disciplina);
                return Resultado.Ok("Disciplina incluída com sucesso.");
            }

            DisciplinaRepositorio.Alterar(disciplina);
            return Resultado.Ok("Disciplina atualizada com sucesso.");
        }
        catch (MySqlException ex)
        {
            return Resultado.Erro("Erro ao acessar o banco de dados: " + ex.Message);
        }
    }

    public static Resultado Excluir(int id)
    {
        if (id <= 0)
            return Resultado.Erro("Selecione uma disciplina na tabela para excluir.");

        try
        {
            if (DisciplinaRepositorio.PossuiVinculos(id))
                return Resultado.Erro("Não é possível excluir esta disciplina porque existem alunos matriculados ou professores vinculados a ela. Remova os vínculos primeiro.");

            DisciplinaRepositorio.Excluir(id);
            return Resultado.Ok("Disciplina excluída com sucesso.");
        }
        catch (MySqlException ex)
        {
            return Resultado.Erro("Erro ao acessar o banco de dados: " + ex.Message);
        }
    }
}