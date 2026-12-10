namespace GerenciamentoEscolar.Models;

public class Aluno
{
    public int Id { get; set; }
    public string Matricula { get; set; } = "";
    public string Nome { get; set; } = "";
    public DateTime DataNascimento { get; set; }
    public string Email { get; set; } = "";

    public override string ToString() => $"{Nome} - {Matricula}";
}