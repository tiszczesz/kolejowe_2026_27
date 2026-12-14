using cw12_files.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
//wstrzyknięcie zależności - wstrzykujemy repozytorium książek
//  do kontrolera
builder.Services.AddScoped<IRepoBooks,FileRepoBooks>();
var app = builder.Build();
app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=List}/{id?}"
    );

app.Run();
