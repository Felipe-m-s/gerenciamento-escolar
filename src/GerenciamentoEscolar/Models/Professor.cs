namespace GerenciamentoEscolar.Models;

public class Professor
{
    public int Id { get; set; }
    public string IdentificacaoFuncional { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Email { get; set; } = "";
    public string AreaAtuacao { get; set; } = "";
}