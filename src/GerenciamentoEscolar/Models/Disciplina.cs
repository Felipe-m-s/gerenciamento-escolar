namespace GerenciamentoEscolar.Models;

public class Disciplina
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nome { get; set; } = "";
    public int CargaHoraria { get; set; }

    public override string ToString() => $"{Nome} ({Codigo})";
}