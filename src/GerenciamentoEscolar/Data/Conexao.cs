using System.Text.Json;
using MySqlConnector;

namespace GerenciamentoEscolar.Data;

public static class Conexao
{
    static readonly string stringConexao = Ler();

    static string Ler()
    {
        var caminho = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        using var doc = JsonDocument.Parse(File.ReadAllText(caminho));
        return doc.RootElement
            .GetProperty("ConnectionStrings")
            .GetProperty("Default")
            .GetString()!;
    }

    public static MySqlConnection Abrir()
    {
        var con = new MySqlConnection(stringConexao);
        con.Open();
        return con;
    }
}