using Shop.WinForms.Models;
using Shop.WinForms.Services;

namespace Shop.WinForms.Forms;

public sealed class ClientsForm : Form
{
    private readonly ClientsApiClient _api;

    private readonly DataGridView _grid = new();
    private readonly Label _statusLabel = new();

    private readonly Button _createButton = new() { Text = "Create" };
    private readonly Button _viewButton = new() { Text = "View" };
    private readonly Button _editButton = new() { Text = "Edit" };
    private readonly Button _deleteButton = new() { Text = "Delete" };
    private readonly Button _refreshButton = new() { Text = "Refresh" };

    public ClientsForm(ClientsApiClient api)
    {
        _api = api;
        InitializeComponent();

        Shown += async (_, _) => await LoadClientsAsync();
    }

    private void InitializeComponent()
    {
        Text = "Clients";

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 45,
            Padding = new Padding(5),
            FlowDirection = FlowDirection.LeftToRight
        };

        foreach (var button in new[]
        {
            _createButton,
            _viewButton,
            _editButton,
            _deleteButton,
            _refreshButton
        })
        {
            button.Width = 90;
            button.Height = 30;
            toolbar.Controls.Add(button);
        }

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AutoGenerateColumns = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        _statusLabel.Dock = DockStyle.Bottom;
        _statusLabel.Height = 25;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;

        Controls.Add(_grid);
        Controls.Add(toolbar);
        Controls.Add(_statusLabel);

        _createButton.Click += async (_, _) => await CreateClientAsync();
        _viewButton.Click += async (_, _) => await ViewClientAsync();
        _editButton.Click += async (_, _) => await EditClientAsync();
        _deleteButton.Click += async (_, _) => await DeleteClientAsync();
        _refreshButton.Click += async (_, _) => await LoadClientsAsync();

        _grid.SelectionChanged += (_, _) => UpdateButtons();
        UpdateButtons();
    }

    private ClientResponseDto? SelectedClient =>
        _grid.CurrentRow?.DataBoundItem as ClientResponseDto;

    private void UpdateButtons()
    {
        var hasSelection = SelectedClient is not null;

        _viewButton.Enabled = hasSelection;
        _editButton.Enabled = hasSelection;
        _deleteButton.Enabled = hasSelection;
    }

    private async Task LoadClientsAsync()
    {
        try
        {
            SetLoading(true);

            var clients = await _api.GetAllAsync();

            _grid.DataSource = null;
            _grid.DataSource = clients;

            if (_grid.Columns["Id"] is not null)
                _grid.Columns["Id"]!.HeaderText = "ID";

            if (_grid.Columns["FirstName"] is not null)
                _grid.Columns["FirstName"]!.HeaderText = "First name";

            if (_grid.Columns["LastName"] is not null)
                _grid.Columns["LastName"]!.HeaderText = "Last name";

            if (_grid.Columns["Patronymic"] is not null)
                _grid.Columns["Patronymic"]!.HeaderText = "Patronymic";

            if (_grid.Columns["Birthday"] is not null)
                _grid.Columns["Birthday"]!.HeaderText = "Birthday";

            _statusLabel.Text = $"Clients: {clients.Count}";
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

    private async Task CreateClientAsync()
    {
        using var editor = new ClientEditorForm();

        if (editor.ShowDialog(this) != DialogResult.OK ||
            editor.Result is null)
            return;

        try
        {
            SetLoading(true);

            var created = await _api.CreateAsync(editor.Result);

            await LoadClientsAsync();
            SelectClient(created.Id);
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

    private async Task ViewClientAsync()
    {
        var selected = SelectedClient;
        if (selected is null)
            return;

        try
        {
            var client = await _api.GetByIdAsync(selected.Id);

            if (client is null)
                return;

            using var details = new ClientDetailsForm(client);
            details.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async Task EditClientAsync()
    {
        var selected = SelectedClient;
        if (selected is null)
            return;

        try
        {
            SetLoading(true);

            var client = await _api.GetByIdAsync(selected.Id);

            if (client is null)
                return;

            using var editor = new ClientEditorForm(client);

            SetLoading(false);

            if (editor.ShowDialog(this) != DialogResult.OK ||
                editor.Result is null)
                return;

            SetLoading(true);

            await _api.UpdateAsync(client.Id, editor.Result);

            await LoadClientsAsync();
            SelectClient(client.Id);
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

    private async Task DeleteClientAsync()
    {
        var selected = SelectedClient;
        if (selected is null)
            return;

        var result = MessageBox.Show(
            $"Delete client {selected.FirstName} {selected.LastName}?",
            "Confirm deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
            return;

        try
        {
            SetLoading(true);

            await _api.DeleteAsync(selected.Id);
            await LoadClientsAsync();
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

    private void SelectClient(long id)
    {
        foreach (DataGridViewRow row in _grid.Rows)
        {
            if (row.DataBoundItem is ClientResponseDto client &&
                client.Id == id)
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
        _refreshButton.Enabled = !loading;
        _grid.Enabled = !loading;

        if (loading)
            _statusLabel.Text = "Loading...";
        else
            UpdateButtons();
    }

    private void ShowError(Exception ex)
    {
        MessageBox.Show(
            ex.Message,
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
