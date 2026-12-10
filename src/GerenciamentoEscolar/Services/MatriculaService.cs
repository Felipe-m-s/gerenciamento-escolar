using GerenciamentoEscolar.Data;
using GerenciamentoEscolar.Models;
using MySqlConnector;

namespace GerenciamentoEscolar.Services;

public static class MatriculaService
{
    public static List<Aluno> ListarAlunosPorDisciplina(int idDisciplina) =>
        MatriculaRepositorio.ListarAlunosPorDisciplina(idDisciplina);

    public static List<Professor> ListarProfessoresPorDisciplina(int idDisciplina) =>
        MatriculaRepositorio.ListarProfessoresPorDisciplina(idDisciplina);

    public static Resultado MatricularAluno(int idAluno, int idDisciplina)
    {
        if (idDisciplina <= 0)
            return Resultado.Erro("Selecione uma disciplina.");
        if (idAluno <= 0)
            return Resultado.Erro("Selecione um aluno para matricular.");

        try
        {
            if (MatriculaRepositorio.ExisteMatricula(idAluno, idDisciplina))
                return Resultado.Erro("Este aluno já está matriculado nesta disciplina.");

            MatriculaRepositorio.IncluirMatricula(idAluno, idDisciplina);
            return Resultado.Ok("Aluno matriculado com sucesso.");
        }
        catch (MySqlException ex)
        {
            return Resultado.Erro("Erro ao acessar o banco de dados: " + ex.Message);
        }
    }

    public static Resultado RemoverMatricula(int idAluno, int idDisciplina)
    {
        if (idDisciplina <= 0)
            return Resultado.Erro("Selecione uma disciplina.");
        if (idAluno <= 0)
            return Resultado.Erro("Selecione um aluno matriculado na lista para remover.");

        try
        {
            MatriculaRepositorio.RemoverMatricula(idAluno, idDisciplina);
            return Resultado.Ok("Matrícula do aluno removida com sucesso.");
        }
        catch (MySqlException ex)
        {
            return Resultado.Erro("Erro ao acessar o banco de dados: " + ex.Message);
        }
    }

    public static Resultado VincularProfessor(int idProfessor, int idDisciplina)
    {
        if (idDisciplina <= 0)
            return Resultado.Erro("Selecione uma disciplina.");
        if (idProfessor <= 0)
            return Resultado.Erro("Selecione um professor para vincular.");

        try
        {
            if (MatriculaRepositorio.ExisteVinculo(idProfessor, idDisciplina))
                return Resultado.Erro("Este professor já está vinculado a esta disciplina.");

            MatriculaRepositorio.IncluirVinculo(idProfessor, idDisciplina);
            return Resultado.Ok("Professor vinculado com sucesso.");
        }
        catch (MySqlException ex)
        {
            return Resultado.Erro("Erro ao acessar o banco de dados: " + ex.Message);
        }
    }

    public static Resultado RemoverVinculo(int idProfessor, int idDisciplina)
    {
        if (idDisciplina <= 0)
            return Resultado.Erro("Selecione uma disciplina.");
        if (idProfessor <= 0)
            return Resultado.Erro("Selecione um professor vinculado na lista para remover.");

        try
        {
            MatriculaRepositorio.RemoverVinculo(idProfessor, idDisciplina);
            return Resultado.Ok("Vínculo do professor removido com sucesso.");
        }
        catch (MySqlException ex)
        {
            return Resultado.Erro("Erro ao acessar o banco de dados: " + ex.Message);
        }
    }
}