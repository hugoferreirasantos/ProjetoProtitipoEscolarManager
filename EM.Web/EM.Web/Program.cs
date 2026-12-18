using EM.Repository.Conexao;
using EM.Repository.Repositorios;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<RepositorioAluno>();

var connectionString =
 builder.Configuration.GetConnectionString("FirebirdConnection")
 ?? throw new InvalidOperationException(
 "ConnectionString FirebirdConnection não configurada.");

builder.Services.AddSingleton(
 new FirebirdConnectionFactory(connectionString));
builder.Services.AddScoped<RepositorioAluno>();
var app = builder.Build();




if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(
 name: "default",
 pattern: "{controller=Aluno}/{action=Index}/{id?}");
app.Run();
