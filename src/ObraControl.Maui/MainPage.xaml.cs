using System.Net.Http.Headers; using System.Net.Http.Json;
namespace ObraControl.Maui;
public partial class MainPage : ContentPage
{
 private readonly HttpClient _http=new();
 // Android emulator: 10.0.2.2 maps to the host PC. For Windows use localhost.
 private string ApiBase => DeviceInfo.Platform==DevicePlatform.Android?"http://10.0.2.2:5000/":"http://localhost:5000/";
 public MainPage(){InitializeComponent();}
 private async void LoginClicked(object sender,EventArgs e){try{_http.BaseAddress=new Uri(ApiBase);var r=await _http.PostAsJsonAsync("api/auth/login",new{email=EmailEntry.Text,password=PasswordEntry.Text});if(!r.IsSuccessStatusCode){MessageLabel.Text="Login failed";return;}var data=await r.Content.ReadFromJsonAsync<LoginDto>();_http.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer",data!.token);MessageLabel.Text=$"Signed in as {data.role}";await LoadDashboard();}catch(Exception ex){MessageLabel.Text=ex.Message;}}
 private async void DashboardClicked(object sender,EventArgs e)=>await LoadDashboard();
 private async Task LoadDashboard(){try{var d=await _http.GetFromJsonAsync<DashboardDto>("api/dashboard");ProjectList.Clear();foreach(var p in d!.projects)ProjectList.Add(new Border{Padding=12,Content=new VerticalStackLayout{Children={new Label{Text=p.projectName,FontAttributes=FontAttributes.Bold},new Label{Text=$"Spent: {p.spent:N2} € / Budget: {p.budget:N2} € ({p.budgetUsagePercent}%)"},new Label{Text=$"Invoices awaiting review: {p.pendingInvoices}"}}}});MessageLabel.Text=$"In review: {d.inReviewCount} · Approved: {d.approvedCount}";}catch(Exception ex){MessageLabel.Text=ex.Message;}}
 private sealed record LoginDto(string token,string name,string email,string role); private sealed record DashboardDto(List<ProjectDto> projects,int inReviewCount,int approvedCount,int rejectedCount); private sealed record ProjectDto(int projectId,string projectName,decimal budget,decimal spent,decimal budgetUsagePercent,int pendingInvoices);
}
