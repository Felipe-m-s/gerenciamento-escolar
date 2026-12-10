using GerenciamentoEscolar.Models;
using MySqlConnector;

namespace GerenciamentoEscolar.Data;

public static class AlunoRepositorio
{
    public static List<Aluno> ListarTodos()
    {
        var lista = new List<Aluno>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT IdAluno, Matricula, Nome, DataNascimento, Email FROM Aluno ORDER BY Nome", con);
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

    public static void Incluir(Aluno aluno)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "INSERT INTO Aluno (Matricula, Nome, DataNascimento, Email) " +
            "VALUES (@matricula, @nome, @nascimento, @email)", con);
        cmd.Parameters.AddWithValue("@matricula", aluno.Matricula);
        cmd.Parameters.AddWithValue("@nome", aluno.Nome);
        cmd.Parameters.AddWithValue("@nascimento", aluno.DataNascimento);
        cmd.Parameters.AddWithValue("@email", aluno.Email);
        cmd.ExecuteNonQuery();
    }

    public static void Alterar(Aluno aluno)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "UPDATE Aluno SET Matricula = @matricula, Nome = @nome, " +
            "DataNascimento = @nascimento, Email = @email WHERE IdAluno = @id", con);
        cmd.Parameters.AddWithValue("@id", aluno.Id);
        cmd.Parameters.AddWithValue("@matricula", aluno.Matricula);
        cmd.Parameters.AddWithValue("@nome", aluno.Nome);
        cmd.Parameters.AddWithValue("@nascimento", aluno.DataNascimento);
        cmd.Parameters.AddWithValue("@email", aluno.Email);
        cmd.ExecuteNonQuery();
    }

    public static void Excluir(int id)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand("DELETE FROM Aluno WHERE IdAluno = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public static bool ExisteMatricula(string matricula, int ignorarId = 0)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT COUNT(*) FROM Aluno WHERE Matricula = @matricula AND IdAluno <> @id", con);
        cmd.Parameters.AddWithValue("@matricula", matricula);
        cmd.Parameters.AddWithValue("@id", ignorarId);
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }

    public static bool PossuiMatriculas(int idAluno)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT COUNT(*) FROM MatriculaAluno WHERE IdAluno = @id", con);
        cmd.Parameters.AddWithValue("@id", idAluno);
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }
}