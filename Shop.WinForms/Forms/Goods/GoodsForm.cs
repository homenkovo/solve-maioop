using Shop.WinForms.Forms;
using Shop.WinForms.Models;
using Shop.WinForms.Services;

namespace Shop.WinForms.Forms;

public sealed class GoodsForm : Form
{
    private readonly GoodsApiClient _api;

    private readonly DataGridView _grid = new();
    private readonly Label _statusLabel = new();

    private readonly Button _createButton = new();
    private readonly Button _viewButton = new();
    private readonly Button _editButton = new();
    private readonly Button _deleteButton = new();
    private readonly Button _refreshButton = new();

    public GoodsForm(GoodsApiClient api)
    {
        _api = api;

        InitializeComponent();

        Shown += async (_, _) => await LoadGoodsAsync();
    }

    private void InitializeComponent()
    {
        Text = "Shop — Goods";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(800, 500);
        Size = new Size(1000, 650);

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 50,
            Padding = new Padding(8)
        };

        ConfigureButton(_createButton, "Create");
        ConfigureButton(_viewButton, "View");
        ConfigureButton(_editButton, "Edit");
        ConfigureButton(_deleteButton, "Delete");
        ConfigureButton(_refreshButton, "Refresh");

        toolbar.Controls.AddRange([
            _createButton,
            _viewButton,
            _editButton,
            _deleteButton,
            _refreshButton
        ]);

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
            DataPropertyName = nameof(GoodResponseDto.Id),
            FillWeight = 15
        });

        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Name",
            DataPropertyName = nameof(GoodResponseDto.Name),
            FillWeight = 50
        });

        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Code",
            DataPropertyName = nameof(GoodResponseDto.Code),
            FillWeight = 35
        });

        _statusLabel.Dock = DockStyle.Bottom;
        _statusLabel.Height = 30;
        _statusLabel.Padding = new Padding(8, 5, 0, 0);

        Controls.Add(_grid);
        Controls.Add(toolbar);
        Controls.Add(_statusLabel);

        _createButton.Click += async (_, _) => await CreateGoodAsync();
        _viewButton.Click += async (_, _) => await ViewGoodAsync();
        _editButton.Click += async (_, _) => await EditGoodAsync();
        _deleteButton.Click += async (_, _) => await DeleteGoodAsync();
        _refreshButton.Click += async (_, _) => await LoadGoodsAsync();

        _grid.CellDoubleClick += async (_, _) => await ViewGoodAsync();
    }

    private static void ConfigureButton(Button button, string text)
    {
        button.Text = text;
        button.AutoSize = true;
        button.Height = 32;
        button.Margin = new Padding(4);
    }

    private GoodResponseDto? SelectedGood =>
        _grid.CurrentRow?.DataBoundItem as GoodResponseDto;

    private async Task LoadGoodsAsync()
    {
        SetLoading(true);

        try
        {
            var goods = await _api.GetAllAsync();

            _grid.DataSource = null;
            _grid.DataSource = goods;

            _statusLabel.Text = $"Goods: {goods.Count}";
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            SetLoading(false);
        }
    }

    private async Task CreateGoodAsync()
    {
        using var form = new GoodEditorForm();

        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var created = await _api.CreateAsync(form.Good!);

            await LoadGoodsAsync();

            SelectGood(created.Id);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async Task ViewGoodAsync()
    {
        var selected = SelectedGood;

        if (selected is null)
            return;

        try
        {
            var good = await _api.GetByIdAsync(selected.Id);

            if (good is null)
                return;

            using var form = new GoodDetailsForm(good);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async Task EditGoodAsync()
    {
        var selected = SelectedGood;

        if (selected is null)
            return;

        try
        {
            var good = await _api.GetByIdAsync(selected.Id);

            if (good is null)
                return;

            using var form = new GoodEditorForm(good);

            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            await _api.UpdateAsync(good.Id, form.Good!);

            await LoadGoodsAsync();

            SelectGood(good.Id);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async Task DeleteGoodAsync()
    {
        var selected = SelectedGood;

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
            await LoadGoodsAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void SelectGood(long id)
    {
        foreach (DataGridViewRow row in _grid.Rows)
        {
            if (row.DataBoundItem is GoodResponseDto good &&
                good.Id == id)
            {
                row.Selected = true;
                _grid.CurrentCell = row.Cells[0];
                break;
            }
        }
    }

    private void SetLoading(bool loading)
    {
        _createButton.Enabled = !loading;
        _viewButton.Enabled = !loading;
        _editButton.Enabled = !loading;
        _deleteButton.Enabled = !loading;
        _refreshButton.Enabled = !loading;
        _grid.Enabled = !loading;

        if (loading)
            _statusLabel.Text = "Loading...";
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
