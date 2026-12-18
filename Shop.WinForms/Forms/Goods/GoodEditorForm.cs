using Shop.WinForms.Models;

namespace Shop.WinForms.Forms;

public sealed class GoodEditorForm : Form
{
    private readonly TextBox _nameTextBox = new();
    private readonly TextBox _codeTextBox = new();

    public GoodUpsertDto? Good { get; private set; }

    public GoodEditorForm(GoodResponseDto? existing = null)
    {
        InitializeComponent(existing);
    }

    private void InitializeComponent(GoodResponseDto? existing)
    {
        var isEditing = existing is not null;

        Text = isEditing ? "Edit Good" : "Create Good";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(400, 210);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 2,
            RowCount = 4
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

        _nameTextBox.Dock = DockStyle.Fill;
        _codeTextBox.Dock = DockStyle.Fill;

        _nameTextBox.Text = existing?.Name ?? "";
        _codeTextBox.Text = existing?.Code ?? "";

        layout.Controls.Add(new Label
        {
            Text = "Name:",
            TextAlign = ContentAlignment.MiddleLeft,
            Dock = DockStyle.Fill
        }, 0, 0);

        layout.Controls.Add(_nameTextBox, 1, 0);

        layout.Controls.Add(new Label
        {
            Text = "Code:",
            TextAlign = ContentAlignment.MiddleLeft,
            Dock = DockStyle.Fill
        }, 0, 1);

        layout.Controls.Add(_codeTextBox, 1, 1);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };

        var saveButton = new Button
        {
            Text = "Save",
            DialogResult = DialogResult.None,
            AutoSize = true
        };

        var cancelButton = new Button
        {
            Text = "Cancel",
            DialogResult = DialogResult.Cancel,
            AutoSize = true
        };

        saveButton.Click += (_, _) => Save();

        buttons.Controls.Add(saveButton);
        buttons.Controls.Add(cancelButton);

        layout.Controls.Add(buttons, 1, 3);

        Controls.Add(layout);

        AcceptButton = saveButton;
        CancelButton = cancelButton;
    }

    private void Save()
    {
        var name = _nameTextBox.Text.Trim();
        var code = _codeTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Name is required.");
            _nameTextBox.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            MessageBox.Show("Code is required.");
            _codeTextBox.Focus();
            return;
        }

        Good = new GoodUpsertDto(name, code);

        DialogResult = DialogResult.OK;
        Close();
    }
}

