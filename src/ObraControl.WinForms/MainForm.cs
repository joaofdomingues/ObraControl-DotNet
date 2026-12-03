using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace ObraControl.WinForms;

public sealed class MainForm : Form
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri("http://localhost:5000/") };
    private readonly TextBox _email = new() { Text = "reviewer@obracontrol.local", Width = 210 };
    private readonly TextBox _password = new() { Width = 150, UseSystemPasswordChar = true };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = true,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private readonly Label _status = new() { AutoSize = true, Padding = new Padding(6, 4, 0, 0) };

    public MainForm()
    {
        Text = "ObraControl — WinForms Reviewer";
        Width = 1160;
        Height = 680;

        var top = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 52,
            Padding = new Padding(8),
            WrapContents = false
        };

        var login = new Button { Text = "Login", Width = 75, Height = 30 };
        login.Click += async (_, _) => await Login();

        var refresh = new Button { Text = "Refresh", Width = 80, Height = 30 };
        refresh.Click += async (_, _) => await LoadInvoices();

        var approve = new Button { Text = "Approve", Width = 85, Height = 30 };
        approve.Click += async (_, _) => await Decide(true);

        var reject = new Button { Text = "Reject", Width = 80, Height = 30 };
        reject.Click += async (_, _) => await Decide(false);

        top.Controls.AddRange(new Control[]
        {
            new Label { Text = "Email", AutoSize = true, Padding = new Padding(0, 6, 0, 0) },
            _email,
            new Label { Text = "Password", AutoSize = true, Padding = new Padding(6, 6, 0, 0) },
            _password,
            login,
            refresh,
            approve,
            reject,
            _status
        });

        Controls.Add(_grid);
        Controls.Add(top);
    }

    private async Task Login()
    {
        try
        {
            var r = await _http.PostAsJsonAsync("api/auth/login", new { email = _email.Text, password = _password.Text });
            if (!r.IsSuccessStatusCode)
            {
                _status.Text = "Login failed";
                return;
            }

            var x = await r.Content.ReadFromJsonAsync<LoginDto>();
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", x!.token);
            _status.Text = $"Signed in: {x.role}";
            await LoadInvoices();
        }
        catch (Exception ex)
        {
            _status.Text = ex.Message;
        }
    }

    private async Task LoadInvoices()
    {
        try
        {
            var items = await _http.GetFromJsonAsync<List<ApiInvoiceDto>>("api/invoices") ?? [];
            _grid.DataSource = items.Select(i => new InvoiceRow(
                i.id,
                i.number,
                i.supplierName,
                i.projectName,
                i.total,
                FormatStatus(i.status)
            )).ToList();
            _status.Text = $"Invoices loaded ({items.Count})";
        }
        catch (Exception ex)
        {
            _status.Text = ex.Message;
        }
    }

    private async Task Decide(bool approve)
    {
        if (_grid.CurrentRow?.Cells["Id"].Value is not int id)
        {
            _status.Text = "Select an invoice";
            return;
        }

        try
        {
            var r = await _http.PostAsJsonAsync($"api/invoices/{id}/decision", new { approve, note = "Reviewed in WinForms demo" });
            _status.Text = r.IsSuccessStatusCode ? "Decision saved" : await r.Content.ReadAsStringAsync();
            await LoadInvoices();
        }
        catch (Exception ex)
        {
            _status.Text = ex.Message;
        }
    }

    private static string FormatStatus(int status) => status switch
    {
        0 => "Validated",
        1 => "InReview",
        2 => "Approved",
        3 => "Rejected",
        _ => status.ToString()
    };

    private sealed record LoginDto(string token, string name, string email, string role);
    private sealed record ApiInvoiceDto(int id, string number, string supplierName, string projectName, decimal total, int status);
    private sealed record InvoiceRow(int Id, string Number, string SupplierName, string ProjectName, decimal Total, string Status);
}
