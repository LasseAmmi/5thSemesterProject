var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
var backendBaseUrl = builder.Configuration.GetValue<string>("BackendBaseUrl")
    ?? "http://localhost:8081/";
builder.Services.AddHttpClient("backend", client =>
{
    client.BaseAddress = new Uri(backendBaseUrl);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();