using Microsoft.Extensions.DependencyInjection;
using Shop.WinForms.Forms;

namespace Shop.WinForms.Forms;

public sealed class MainForm : Form
{
    private readonly IServiceProvider _services;

    public MainForm(IServiceProvider services)
    {
        _services = services;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "Shop Management";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 600);
        Size = new Size(1100, 700);

        var tabs = new TabControl
        {
            Dock = DockStyle.Fill
        };

        var shopsPage = new TabPage("Shops");
        var goodsPage = new TabPage("Goods");
        var clientsPage = new TabPage("Clients");

        shopsPage.Controls.Add(CreateTabContent<ShopsForm>());
        goodsPage.Controls.Add(CreateTabContent<GoodsForm>());
        clientsPage.Controls.Add(CreateTabContent<ClientsForm>());

        tabs.TabPages.Add(shopsPage);
        tabs.TabPages.Add(goodsPage);
        tabs.TabPages.Add(clientsPage);

        Controls.Add(tabs);
    }

    private Control CreateTabContent<TForm>() where TForm : Form
    {
        var form = _services.GetRequiredService<TForm>();

        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;

        form.Visible = true;

        return form;
    }
}

