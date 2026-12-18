using Shop.WinForms.Models;
using Shop.WinForms.Services;

namespace Shop.WinForms.Forms;

public sealed class ShopsForm : Form
{
    private readonly ShopsApiClient _api;

    private readonly DataGridView _grid = new();
    private readonly FlowLayoutPanel _toolbar = new();

    public ShopsForm(ShopsApiClient api)
    {
        _api = api;

        InitializeComponent();

        Shown += async (_, _) => await LoadShopsAsync();
    }

    private void InitializeComponent()
    {
        Text = "Shop — Shops";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(700, 400);
        Size = new Size(900, 550);

        _toolbar.Dock = DockStyle.Top;
        _toolbar.Height = 50;
        _toolbar.Padding = new Padding(8);

        AddButton("Create", CreateShopAsync);
        AddButton("View", ViewShopAsync);
        AddButton("Edit", EditShopAsync);
        AddButton("Delete", DeleteShopAsync);
        AddButton("Refresh", LoadShopsAsync);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.MultiSelect = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoGenerateColumns = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "ID",
            DataPropertyName = nameof(ShopResponseDto.Id),
            FillWeight = 15
        });

        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Name",
            DataPropertyName = nameof(ShopResponseDto.Name),
            FillWeight = 50
        });

        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Code",
            DataPropertyName = nameof(ShopResponseDto.Code),
            FillWeight = 35
        });

        Controls.Add(_grid);
        Controls.Add(_toolbar);

        _grid.CellDoubleClick += async (_, _) => await ViewShopAsync();
    }

    private void AddButton(string text, Func<Task> action)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            Height = 32,
            Margin = new Padding(4)
        };

        button.Click += async (_, _) => await action();

        _toolbar.Controls.Add(button);
    }

    private ShopResponseDto? SelectedShop =>
        _grid.CurrentRow?.DataBoundItem as ShopResponseDto;

    private async Task LoadShopsAsync()
    {
        try
        {
            var shops = await _api.GetAllAsync();

            _grid.DataSource = null;
            _grid.DataSource = shops;
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async Task CreateShopAsync()
    {
        using var form = new ShopEditorForm();

        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            await _api.CreateAsync(form.Shop!);
            await LoadShopsAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async Task ViewShopAsync()
    {
        var selected = SelectedShop;

        if (selected is null)
            return;

        try
        {
            var shop = await _api.GetByIdAsync(selected.Id);

            if (shop is null)
                return;

            using var form = new ShopDetailsForm(shop);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async Task EditShopAsync()
    {
        var selected = SelectedShop;

        if (selected is null)
            return;

        try
        {
            var shop = await _api.GetByIdAsync(selected.Id);

            if (shop is null)
                return;

            using var form = new ShopEditorForm(shop);

            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            await _api.UpdateAsync(shop.Id, form.Shop!);
            await LoadShopsAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async Task DeleteShopAsync()
    {
        var selected = SelectedShop;

        if (selected is null)
            return;

        var result = MessageBox.Show(
            $"Delete '{selected.Name}'?",
            "Confirm deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );

        if (result != DialogResult.Yes)
            return;

        try
        {
            await _api.DeleteAsync(selected.Id);
            await LoadShopsAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void ShowError(Exception ex)
    {
        MessageBox.Show(
            ex.Message,
            "API Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        );
    }
}
