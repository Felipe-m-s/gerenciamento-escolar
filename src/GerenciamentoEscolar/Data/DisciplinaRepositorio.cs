using GerenciamentoEscolar.Models;
using MySqlConnector;

namespace GerenciamentoEscolar.Data;

public static class DisciplinaRepositorio
{
    public static List<Disciplina> ListarTodos()
    {
        var lista = new List<Disciplina>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT IdDisciplina, Codigo, Nome, CargaHoraria FROM Disciplina ORDER BY Nome", con);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Disciplina
            {
                Id = reader.GetInt32("IdDisciplina"),
                Codigo = reader.GetString("Codigo"),
                Nome = reader.GetString("Nome"),
                CargaHoraria = reader.GetInt32("CargaHoraria")
            });
        }

        return lista;
    }

    public static void Incluir(Disciplina disciplina)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "INSERT INTO Disciplina (Codigo, Nome, CargaHoraria) " +
            "VALUES (@codigo, @nome, @carga)", con);
        cmd.Parameters.AddWithValue("@codigo", disciplina.Codigo);
        cmd.Parameters.AddWithValue("@nome", disciplina.Nome);
        cmd.Parameters.AddWithValue("@carga", disciplina.CargaHoraria);
        cmd.ExecuteNonQuery();
    }

    public static void Alterar(Disciplina disciplina)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "UPDATE Disciplina SET Codigo = @codigo, Nome = @nome, " +
            "CargaHoraria = @carga WHERE IdDisciplina = @id", con);
        cmd.Parameters.AddWithValue("@id", disciplina.Id);
        cmd.Parameters.AddWithValue("@codigo", disciplina.Codigo);
        cmd.Parameters.AddWithValue("@nome", disciplina.Nome);
        cmd.Parameters.AddWithValue("@carga", disciplina.CargaHoraria);
        cmd.ExecuteNonQuery();
    }

    public static void Excluir(int id)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand("DELETE FROM Disciplina WHERE IdDisciplina = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public static bool ExisteCodigo(string codigo, int ignorarId = 0)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT COUNT(*) FROM Disciplina WHERE Codigo = @codigo AND IdDisciplina <> @id", con);
        cmd.Parameters.AddWithValue("@codigo", codigo);
        cmd.Parameters.AddWithValue("@id", ignorarId);
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }

    public static bool PossuiVinculos(int idDisciplina)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT (SELECT COUNT(*) FROM MatriculaAluno WHERE IdDisciplina = @id) + " +
            "(SELECT COUNT(*) FROM VinculoProfessor WHERE IdDisciplina = @id)", con);
        cmd.Parameters.AddWithValue("@id", idDisciplina);
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }
}