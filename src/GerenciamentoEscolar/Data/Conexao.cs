using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace GerenciamentoEscolar.Data;

public static class Conexao
{
    private static readonly IConfiguration Config = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json")
        .Build();

    public static MySqlConnection Criar() =>
        new(Config.GetConnectionString("Default"));
}