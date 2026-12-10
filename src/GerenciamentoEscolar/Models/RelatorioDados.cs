namespace GerenciamentoEscolar.Models;

public class RelatorioDados
{
    public string Titulo { get; set; } = "";
    public string FiltroDescricao { get; set; } = "";
    public List<string> Colunas { get; set; } = new();
    public List<string[]> Linhas { get; set; } = new();
}