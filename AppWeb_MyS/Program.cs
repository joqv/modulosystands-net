var builder = WebApplication.CreateBuilder(args);

// ----------------------------
// Servicios
// ----------------------------

// Agregar controladores con vistas y filtro global de autorización
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AppWeb_MyS_Grupo5.Filters.AutorizacionAttribute());
});

// Habilitar sesión
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Duración de la sesión
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// ----------------------------
// Pipeline HTTP
// ----------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Activar sesión
app.UseSession();

// ----------------------------
// Middleware para deshabilitar cache
// Evita que el navegador muestre páginas previas al usar "atrás" después de cerrar sesión
// ----------------------------
app.Use(async (context, next) =>
{
    context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
    context.Response.Headers["Pragma"] = "no-cache";
    context.Response.Headers["Expires"] = "0";
    await next();
});

// Middleware de autorización
app.UseAuthorization();

// Ruta por defecto
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();
