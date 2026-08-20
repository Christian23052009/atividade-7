using Microsoft.EntityFrameworkCore;
using SistemaAgendamentos.Data;

var builder = WebApplication.CreateBuilder(args);

// Configura o DbContext com a String de Conexão do appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Adiciona os serviços do MVC (Controllers e Views)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configurações de ambiente HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Rota padrão apontando para a tela de Agendamentos
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Agendamentos}/{action=Index}/{id?}");

app.Run();