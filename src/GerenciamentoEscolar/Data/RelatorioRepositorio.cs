using GerenciamentoEscolar.Models;
using MySqlConnector;

namespace GerenciamentoEscolar.Data;

public static class RelatorioRepositorio
{
    public static RelatorioDados AlunosPorDisciplina(int? idDisciplina, string nomeDisciplina)
    {
        var relatorio = new RelatorioDados
        {
            Titulo = "Alunos por disciplina",
            FiltroDescricao = nomeDisciplina,
            Colunas = new List<string> { "Matrícula", "Aluno", "Disciplina" }
        };

        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT a.Matricula, a.Nome AS Aluno, CONCAT(d.Codigo, ' - ', d.Nome) AS Disciplina " +
            "FROM MatriculaAluno m " +
            "INNER JOIN Aluno a ON a.IdAluno = m.IdAluno " +
            "INNER JOIN Disciplina d ON d.IdDisciplina = m.IdDisciplina " +
            "WHERE (@idDisciplina IS NULL OR d.IdDisciplina = @idDisciplina) " +
            "ORDER BY d.Nome, a.Nome", con);
        cmd.Parameters.AddWithValue("@idDisciplina", (object?)idDisciplina ?? DBNull.Value);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            relatorio.Linhas.Add(new[]
            {
                reader.GetString("Matricula"),
                reader.GetString("Aluno"),
                reader.GetString("Disciplina")
            });
        }

        return relatorio;
    }

    public static RelatorioDados ProfessoresPorDisciplina(int? idDisciplina, string nomeDisciplina)
    {
        var relatorio = new RelatorioDados
        {
            Titulo = "Professores por disciplina",
            FiltroDescricao = nomeDisciplina,
            Colunas = new List<string> { "Identificação funcional", "Professor", "Área de atuação", "Disciplina" }
        };

        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT p.IdentificacaoFuncional, p.Nome AS Professor, p.AreaAtuacao, " +
            "CONCAT(d.Codigo, ' - ', d.Nome) AS Disciplina " +
            "FROM VinculoProfessor v " +
            "INNER JOIN Professor p ON p.IdProfessor = v.IdProfessor " +
            "INNER JOIN Disciplina d ON d.IdDisciplina = v.IdDisciplina " +
            "WHERE (@idDisciplina IS NULL OR d.IdDisciplina = @idDisciplina) " +
            "ORDER BY d.Nome, p.Nome", con);
        cmd.Parameters.AddWithValue("@idDisciplina", (object?)idDisciplina ?? DBNull.Value);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            relatorio.Linhas.Add(new[]
            {
                reader.GetString("IdentificacaoFuncional"),
                reader.GetString("Professor"),
                reader.GetString("AreaAtuacao"),
                reader.GetString("Disciplina")
            });
        }

        return relatorio;
    }

    public static RelatorioDados ResumoDisciplinas()
    {
        var relatorio = new RelatorioDados
        {
            Titulo = "Disciplinas: código e carga horária",
            FiltroDescricao = "Não aplicável",
            Colunas = new List<string> { "Código", "Disciplina", "Carga horária" }
        };

        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT Codigo, Nome, CargaHoraria FROM Disciplina ORDER BY Nome", con);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            relatorio.Linhas.Add(new[]
            {
                reader.GetString("Codigo"),
                reader.GetString("Nome"),
                $"{reader.GetInt32("CargaHoraria")} h"
            });
        }

        return relatorio;
    }

    public static (int Alunos, int Professores, int Disciplinas) ObterTotais()
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT " +
            "(SELECT COUNT(*) FROM Aluno), " +
            "(SELECT COUNT(*) FROM Professor), " +
            "(SELECT COUNT(*) FROM Disciplina)", con);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return (
                Convert.ToInt32(reader.GetInt64(0)),
                Convert.ToInt32(reader.GetInt64(1)),
                Convert.ToInt32(reader.GetInt64(2))
            );
        }

        return (0, 0, 0);
    }
}