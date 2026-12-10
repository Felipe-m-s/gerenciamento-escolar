using GerenciamentoEscolar.Models;
using MySqlConnector;

namespace GerenciamentoEscolar.Data;

public static class ProfessorRepositorio
{
    public static List<Professor> ListarTodos()
    {
        var lista = new List<Professor>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT IdProfessor, IdentificacaoFuncional, Nome, Email, AreaAtuacao " +
            "FROM Professor ORDER BY Nome", con);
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

    public static void Incluir(Professor professor)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "INSERT INTO Professor (IdentificacaoFuncional, Nome, Email, AreaAtuacao) " +
            "VALUES (@identificacao, @nome, @email, @area)", con);
        cmd.Parameters.AddWithValue("@identificacao", professor.IdentificacaoFuncional);
        cmd.Parameters.AddWithValue("@nome", professor.Nome);
        cmd.Parameters.AddWithValue("@email", professor.Email);
        cmd.Parameters.AddWithValue("@area", professor.AreaAtuacao);
        cmd.ExecuteNonQuery();
    }

    public static void Alterar(Professor professor)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "UPDATE Professor SET IdentificacaoFuncional = @identificacao, Nome = @nome, " +
            "Email = @email, AreaAtuacao = @area WHERE IdProfessor = @id", con);
        cmd.Parameters.AddWithValue("@id", professor.Id);
        cmd.Parameters.AddWithValue("@identificacao", professor.IdentificacaoFuncional);
        cmd.Parameters.AddWithValue("@nome", professor.Nome);
        cmd.Parameters.AddWithValue("@email", professor.Email);
        cmd.Parameters.AddWithValue("@area", professor.AreaAtuacao);
        cmd.ExecuteNonQuery();
    }

    public static void Excluir(int id)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand("DELETE FROM Professor WHERE IdProfessor = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public static bool ExisteIdentificacao(string identificacao, int ignorarId = 0)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT COUNT(*) FROM Professor WHERE IdentificacaoFuncional = @identificacao AND IdProfessor <> @id", con);
        cmd.Parameters.AddWithValue("@identificacao", identificacao);
        cmd.Parameters.AddWithValue("@id", ignorarId);
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }

    public static bool PossuiVinculos(int idProfessor)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT COUNT(*) FROM VinculoProfessor WHERE IdProfessor = @id", con);
        cmd.Parameters.AddWithValue("@id", idProfessor);
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }
}