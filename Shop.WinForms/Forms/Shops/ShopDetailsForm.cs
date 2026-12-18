using Shop.WinForms.Models;

namespace Shop.WinForms.Forms;

public sealed class ShopDetailsForm : Form
{
    public ShopDetailsForm(ShopResponseDto shop)
    {
        InitializeComponent(shop);
    }

    private void InitializeComponent(ShopResponseDto shop)
    {
        Text = "Shop Details";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(400, 220);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 2,
            RowCount = 4
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        AddRow(layout, "ID:", shop.Id.ToString(), 0);
        AddRow(layout, "Name:", shop.Name, 1);
        AddRow(layout, "Code:", shop.Code, 2);

        var closeButton = new Button
        {
            Text = "Close",
            AutoSize = true,
            DialogResult = DialogResult.OK,
            Anchor = AnchorStyles.Right
        };

        layout.Controls.Add(closeButton, 1, 3);

        Controls.Add(layout);

        AcceptButton = closeButton;
    }

    private static void AddRow(
        TableLayoutPanel layout,
        string title,
        string value,
        int row)
    {
        layout.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, row);

        layout.Controls.Add(new Label
        {
            Text = value,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        }, 1, row);
    }
}

