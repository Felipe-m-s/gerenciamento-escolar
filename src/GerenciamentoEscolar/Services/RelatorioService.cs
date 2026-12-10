using GerenciamentoEscolar.Data;
using GerenciamentoEscolar.Models;

namespace GerenciamentoEscolar.Services;

public static class RelatorioService
{
    public static RelatorioDados Gerar(int tipoRelatorio, Disciplina? disciplinaFiltro)
    {
        int? idDisciplina = disciplinaFiltro?.Id;
        string nomeDisciplina = disciplinaFiltro != null
            ? disciplinaFiltro.ToString()
            : "Todas as disciplinas";

        return tipoRelatorio switch
        {
            0 => RelatorioRepositorio.AlunosPorDisciplina(idDisciplina, nomeDisciplina),
            1 => RelatorioRepositorio.ProfessoresPorDisciplina(idDisciplina, nomeDisciplina),
            2 => RelatorioRepositorio.ResumoDisciplinas(),
            _ => throw new ArgumentOutOfRangeException(nameof(tipoRelatorio), "Tipo de relatório inválido.")
        };
    }

    public static (int Alunos, int Professores, int Disciplinas) ObterTotais() =>
        RelatorioRepositorio.ObterTotais();
}