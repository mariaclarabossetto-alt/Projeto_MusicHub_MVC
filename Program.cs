using DotNetEnv;
using Microsoft.AspNetCore.Authentication.Cookies;
<<<<<<< HEAD
=======
using Microsoft.AspNetCore.Identity;
>>>>>>> 1bb4a6fbfa06a69a6d9a5532f5f38784199c024c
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

<<<<<<< HEAD
// 1. Configura a autenticação por Cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Home/Index";       // Altere para "/Usuario/Login" quando criar a tela de login
        options.AccessDeniedPath = "/Home/Index";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });
=======
// --------------------------------------------------------------------------------------------------------
//tem  que ser encima do var = builder

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    // Página para onde o usuário será direcionado caso não esteja autenticado
    options.LoginPath = "/Login/Index";

    // Página para onde o usuário será direcionado caso não tenha permissão
    options.AccessDeniedPath = "/Login/AcessoNegado";

    // Define o tempo de validade da autenticação
    options.ExpireTimeSpan = TimeSpan.FromHours(2);

    // Renova a validade da autenticação conforme a atividade do usuário
    options.SlidingExpiration = true;
});

//Registra os recursos de autorização
builder.Services.AddAuthorization();

//Registra o serviço responsável pela geração e validação de hash de senhas
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
>>>>>>> 1bb4a6fbfa06a69a6d9a5532f5f38784199c024c

var app = builder.Build();
// ---------------------------------------------------------------------------------------------------------


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// 2. Ativa a autenticação (sempre ANTES do UseAuthorization)
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();