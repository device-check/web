using application.Interfaces;
using application.UseCases.ComputerPhysicalLocationUseCases;
using application.UseCases.ComputerUseCases;
using infrastructure.HttpClients;
using interface_adapters.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient<IComputerHttpClient, ComputerHttpClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Gateway:Url"]!);
});

builder.Services.AddHttpClient<IComputerPhysicalLocationHttpClient, ComputerPhysicalLocationHttpClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Gateway:Url"]!);
});

builder.Services.AddScoped<GetComputerUseCase>();
builder.Services.AddScoped<GetComputerPhysicalLocationUseCase>();
builder.Services.AddScoped<AddComputerUseCase>();
builder.Services.AddScoped<UpdateComputerUseCase>();
builder.Services.AddScoped<DeleteComputerUseCase>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
