using Shop.WinForms.Models;

namespace Shop.WinForms.Forms;

public sealed class ClientEditorForm : Form
{
    private readonly TextBox _firstNameTextBox = new();
    private readonly TextBox _lastNameTextBox = new();
    private readonly TextBox _patronymicTextBox = new();
    private readonly DateTimePicker _birthdayPicker = new();

    public ClientUpsertDto? Result { get; private set; }

    public ClientEditorForm(ClientResponseDto? client = null)
    {
        InitializeComponent();

        if (client is not null)
        {
            _firstNameTextBox.Text = client.FirstName;
            _lastNameTextBox.Text = client.LastName;
            _patronymicTextBox.Text = client.Patronymic ?? "";
            _birthdayPicker.Value = client.Birthday.ToDateTime(
                TimeOnly.MinValue);
        }
    }

    private void InitializeComponent()
    {
        Text = "Client";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(400, 280);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 2,
            RowCount = 5
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddField(layout, "First name:", _firstNameTextBox, 0);
        AddField(layout, "Last name:", _lastNameTextBox, 1);
        AddField(layout, "Patronymic:", _patronymicTextBox, 2);

        _birthdayPicker.Format = DateTimePickerFormat.Short;
        AddField(layout, "Birthday:", _birthdayPicker, 3);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };

        var saveButton = new Button
        {
            Text = "Save",
            DialogResult = DialogResult.None,
            Width = 90
        };

        var cancelButton = new Button
        {
            Text = "Cancel",
            DialogResult = DialogResult.Cancel,
            Width = 90
        };

        saveButton.Click += SaveButton_Click;

        buttons.Controls.Add(saveButton);
        buttons.Controls.Add(cancelButton);

        layout.Controls.Add(buttons, 1, 4);
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));

        Controls.Add(layout);

        AcceptButton = saveButton;
        CancelButton = cancelButton;
    }

    private static void AddField(
        TableLayoutPanel layout,
        string label,
        Control control,
        int row)
    {
        layout.Controls.Add(new Label
        {
            Text = label,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, row);

        control.Dock = DockStyle.Fill;
        layout.Controls.Add(control, 1, row);
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        var firstName = _firstNameTextBox.Text.Trim();
        var lastName = _lastNameTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName))
        {
            MessageBox.Show(
                "First name and last name are required.",
                "Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        Result = new ClientUpsertDto(
            firstName,
            lastName,
            string.IsNullOrWhiteSpace(_patronymicTextBox.Text)
                ? null
                : _patronymicTextBox.Text.Trim(),
            DateOnly.FromDateTime(_birthdayPicker.Value));

        DialogResult = DialogResult.OK;
        Close();
    }
}
