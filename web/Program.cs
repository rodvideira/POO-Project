using GestaoDesportiva;

var builder = WebApplication.CreateBuilder(args);

var repo = new RepositorioDados();
repo.Carregar();
builder.Services.AddSingleton(repo);
builder.Services.AddRazorPages();

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
app.Run();
