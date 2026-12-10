using System.Globalization;
using Microsoft.AspNetCore.Localization;
using OficinaMecanica.Application;
using OficinaMecanica.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Camadas da aplicação
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

// MVC (Razor) + API
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Oficina Mecânica API", Version = "v1" });
});

var app = builder.Build();

// Cultura pt-BR (datas e moeda em R$). O separador decimal numérico é o ponto
// para ser compatível com <input type="number"> e com a validação do jQuery.
var cultura = (CultureInfo)new CultureInfo("pt-BR").Clone();
cultura.NumberFormat.NumberDecimalSeparator = ".";
cultura.NumberFormat.NumberGroupSeparator = "";
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = new[] { cultura },
    SupportedUICultures = new[] { cultura }
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
