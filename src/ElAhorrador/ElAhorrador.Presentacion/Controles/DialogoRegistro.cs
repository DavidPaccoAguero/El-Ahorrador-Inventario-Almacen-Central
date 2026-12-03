using System.Data;

namespace ElAhorrador.Presentacion.Controles;

public partial class DialogoRegistro : Form
{
    private Action? _guardar;

    public DialogoRegistro()
    {
        InitializeComponent();
    }

    public DialogoRegistro(string titulo) : this()
    {
        Text = titulo;
    }

    public Control Campo(string etiqueta, Control control)
    {
        int fila = panelCampos.RowCount++;
        panelCampos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelCampos.Controls.Add(new Label { Text = etiqueta, AutoSize = true, Anchor = AnchorStyles.Left }, 0, fila);
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = new Padding(3, 4, 3, 4);
        panelCampos.Controls.Add(control, 1, fila);
        return control;
    }

    public TextBox Texto(string etiqueta, string? valor, int maximo, bool multilinea = false) =>
        (TextBox)Campo(etiqueta, new TextBox { Text = valor ?? "", MaxLength = maximo, Multiline = multilinea,
            Height = multilinea ? 72 : 27 });

    public CheckBox Casilla(string etiqueta, bool valor) =>
        (CheckBox)Campo(etiqueta, new CheckBox { Checked = valor, AutoSize = true });

    public ComboBox Lista(string etiqueta, DataTable fuente, string valor, string texto, int? seleccionado)
    {
        var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        combo.DisplayMember = texto;
        combo.ValueMember = valor;
        combo.DataSource = fuente;
        Campo(etiqueta, combo);
        if (seleccionado.HasValue)
            combo.SelectedValue = seleccionado.Value;
        return combo;
    }

    public void Abrir(Control dueno, Action guardar, Action actualizar)
    {
        _guardar = guardar;
        try
        {
            if (ShowDialog(dueno) == DialogResult.OK)
                actualizar();
        }
        finally
        {
            _guardar = null;
        }
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (_guardar is null)
            return;

        try
        {
            _guardar();
            DialogResult = DialogResult.OK;
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(this, ex.Message, "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
