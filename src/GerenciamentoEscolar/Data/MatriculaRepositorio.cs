using GerenciamentoEscolar.Models;
using MySqlConnector;

namespace GerenciamentoEscolar.Data;

public static class MatriculaRepositorio
{
    public static List<Aluno> ListarAlunosPorDisciplina(int idDisciplina)
    {
        var lista = new List<Aluno>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT a.IdAluno, a.Matricula, a.Nome, a.DataNascimento, a.Email " +
            "FROM Aluno a " +
            "INNER JOIN MatriculaAluno m ON m.IdAluno = a.IdAluno " +
            "WHERE m.IdDisciplina = @idDisciplina " +
            "ORDER BY a.Nome", con);
        cmd.Parameters.AddWithValue("@idDisciplina", idDisciplina);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Aluno
            {
                Id = reader.GetInt32("IdAluno"),
                Matricula = reader.GetString("Matricula"),
                Nome = reader.GetString("Nome"),
                DataNascimento = reader.GetDateTime("DataNascimento"),
                Email = reader.GetString("Email")
            });
        }

        return lista;
    }

    public static bool ExisteMatricula(int idAluno, int idDisciplina)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT COUNT(*) FROM MatriculaAluno " +
            "WHERE IdAluno = @idAluno AND IdDisciplina = @idDisciplina", con);
        cmd.Parameters.AddWithValue("@idAluno", idAluno);
        cmd.Parameters.AddWithValue("@idDisciplina", idDisciplina);
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }

    public static void IncluirMatricula(int idAluno, int idDisciplina)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "INSERT INTO MatriculaAluno (IdAluno, IdDisciplina) " +
            "VALUES (@idAluno, @idDisciplina)", con);
        cmd.Parameters.AddWithValue("@idAluno", idAluno);
        cmd.Parameters.AddWithValue("@idDisciplina", idDisciplina);
        cmd.ExecuteNonQuery();
    }

    public static void RemoverMatricula(int idAluno, int idDisciplina)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "DELETE FROM MatriculaAluno " +
            "WHERE IdAluno = @idAluno AND IdDisciplina = @idDisciplina", con);
        cmd.Parameters.AddWithValue("@idAluno", idAluno);
        cmd.Parameters.AddWithValue("@idDisciplina", idDisciplina);
        cmd.ExecuteNonQuery();
    }

    public static List<Professor> ListarProfessoresPorDisciplina(int idDisciplina)
    {
        var lista = new List<Professor>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT p.IdProfessor, p.IdentificacaoFuncional, p.Nome, p.Email, p.AreaAtuacao " +
            "FROM Professor p " +
            "INNER JOIN VinculoProfessor v ON v.IdProfessor = p.IdProfessor " +
            "WHERE v.IdDisciplina = @idDisciplina " +
            "ORDER BY p.Nome", con);
        cmd.Parameters.AddWithValue("@idDisciplina", idDisciplina);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Professor
            {
                Id = reader.GetInt32("IdProfessor"),
                IdentificacaoFuncional = reader.GetString("IdentificacaoFuncional"),
                Nome = reader.GetString("Nome"),
                Email = reader.GetString("Email"),
                AreaAtuacao = reader.GetString("AreaAtuacao")
            });
        }

        return lista;
    }

    public static bool ExisteVinculo(int idProfessor, int idDisciplina)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT COUNT(*) FROM VinculoProfessor " +
            "WHERE IdProfessor = @idProfessor AND IdDisciplina = @idDisciplina", con);
        cmd.Parameters.AddWithValue("@idProfessor", idProfessor);
        cmd.Parameters.AddWithValue("@idDisciplina", idDisciplina);
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }

    public static void IncluirVinculo(int idProfessor, int idDisciplina)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "INSERT INTO VinculoProfessor (IdProfessor, IdDisciplina) " +
            "VALUES (@idProfessor, @idDisciplina)", con);
        cmd.Parameters.AddWithValue("@idProfessor", idProfessor);
        cmd.Parameters.AddWithValue("@idDisciplina", idDisciplina);
        cmd.ExecuteNonQuery();
    }

    public static void RemoverVinculo(int idProfessor, int idDisciplina)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "DELETE FROM VinculoProfessor " +
            "WHERE IdProfessor = @idProfessor AND IdDisciplina = @idDisciplina", con);
        cmd.Parameters.AddWithValue("@idProfessor", idProfessor);
        cmd.Parameters.AddWithValue("@idDisciplina", idDisciplina);
        cmd.ExecuteNonQuery();
    }
}