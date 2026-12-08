using DotNetEnv;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;

// Carrega as variáveis de ambiente.
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configura a conexão com o banco de dados.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexaoPadrao")
    )
);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Página para qual o usuário será direcionado caso não esteja autenticado.
        options.LoginPath = "/Login/Index";

        // Página para qual o usuário será direcionado caso não tenha permisão
        options.AccessDeniedPath = "/Login/AcessoNegado";

        // Define o tempo de validade da autenticação
        options.ExpireTimeSpan = TimeSpan.FromHours(2);

        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

var app = builder.Build();

// using (var scope = app.Services.CreateScope())
// {
//     // Obtém o contexto do banco de dados.
//     var contexto = scope.ServiceProvider.GetRequiredService<AppDbContext>();

//     // Obtém o serviço responsável pela geração do hash.
//     var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();

//     // Busca os usuários que ainda possuem a senha de teste em texto puro.
//     var usuarios = contexto.Usuario
//         .Where(u => u.Senha == "Senai@123")
//         .ToList();

//     foreach (var usuario in usuarios)
//     {
//         // Gera o hash da senha do usuário.
//         usuario.Senha = passwordHasher.HashPassword(usuario, usuario.Senha);
//     }

//     // Salva as alterações no banco de dados.
//     contexto.SaveChanges();
// }

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
