using Shop.WinForms.Models;

namespace Shop.WinForms.Forms;

public sealed class ClientDetailsForm : Form
{
    public ClientDetailsForm(ClientResponseDto client)
    {
        Text = $"Client #{client.Id}";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(400, 260);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 2,
            RowCount = 5
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(layout, "ID:", client.Id.ToString(), 0);
        AddRow(layout, "First name:", client.FirstName, 1);
        AddRow(layout, "Last name:", client.LastName, 2);
        AddRow(layout, "Patronymic:", client.Patronymic ?? "—", 3);
        AddRow(layout, "Birthday:", client.Birthday.ToString("d"), 4);

        Controls.Add(layout);
    }

    private static void AddRow(
        TableLayoutPanel layout,
        string label,
        string value,
        int row)
    {
        layout.Controls.Add(new Label
        {
            Text = label,
            AutoSize = true,
            Anchor = AnchorStyles.Left
        }, 0, row);

        layout.Controls.Add(new Label
        {
            Text = value,
            AutoSize = true,
            Anchor = AnchorStyles.Left
        }, 1, row);
    }
}
