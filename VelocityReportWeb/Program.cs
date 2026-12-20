using VelocityReportWeb.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Typed HttpClient: ApiClientService gets an HttpClient that already points to the API
builder.Services.AddHttpClient<ApiClientService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"]!);
});

builder.Services.AddScoped<ReportServices>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();
