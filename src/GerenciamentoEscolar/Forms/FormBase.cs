namespace GerenciamentoEscolar;

// Base de todas as telas: menu horizontal igual em todas e navegação entre telas.
public partial class FormBase : Form
{
    static readonly Dictionary<Type, FormBase> telas = new();

    public FormBase()
    {
        InitializeComponent();

        // destaca no menu a tela atual
        ToolStripMenuItem? atual = this switch
        {
            FormInicio => itemInicio,
            FormAlunos => itemAlunos,
            FormProfessores => itemProfessores,
            FormDisciplinas => itemDisciplinas,
            FormMatriculas => itemMatriculas,
            FormRelatorios => itemRelatorios,
            _ => null
        };
        if (atual != null) atual.Font = new Font(Font, FontStyle.Bold);

        telas[GetType()] = this;
        FormClosed += (s, e) => Application.Exit();
    }

    protected override void OnLoad(EventArgs e)
    {
        menuPrincipal.SendToBack(); // garante que o menu fique no topo, acima dos controles da tela
        base.OnLoad(e);
    }

    void itemInicio_Click(object? sender, EventArgs e) => Ir(typeof(FormInicio));

    void itemAlunos_Click(object? sender, EventArgs e) => Ir(typeof(FormAlunos));

    void itemProfessores_Click(object? sender, EventArgs e) => Ir(typeof(FormProfessores));

    void itemDisciplinas_Click(object? sender, EventArgs e) => Ir(typeof(FormDisciplinas));

    void itemMatriculas_Click(object? sender, EventArgs e) => Ir(typeof(FormMatriculas));

    void itemRelatorios_Click(object? sender, EventArgs e) => Ir(typeof(FormRelatorios));

    protected void Ir(Type tela)
    {
        if (tela == GetType()) return;
        if (!telas.TryGetValue(tela, out var destino))
            destino = (FormBase)Activator.CreateInstance(tela)!;
        destino.Location = Location;
        destino.Show();
        Hide();
    }
}