namespace GerenciamentoEscolar;

public partial class FormInicio : FormBase
{
    public FormInicio()
    {
        InitializeComponent();
    }

    void btnNovoAluno_Click(object? sender, EventArgs e) => Ir(typeof(FormAlunos));

    void btnNovoProfessor_Click(object? sender, EventArgs e) => Ir(typeof(FormProfessores));

    void btnNovaDisciplina_Click(object? sender, EventArgs e) => Ir(typeof(FormDisciplinas));

    void btnMatriculas_Click(object? sender, EventArgs e) => Ir(typeof(FormMatriculas));

    void btnRelatorio_Click(object? sender, EventArgs e) => Ir(typeof(FormRelatorios));
}