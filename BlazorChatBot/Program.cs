using BlazorChatBot.Components;
using BlazorChatBot.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var chatApiBaseUrl = builder.Configuration["ChatApi:BaseUri"];
builder.Services.AddHttpClient("ChatApi", client =>
{
    client.BaseAddress = new Uri(chatApiBaseUrl);
});

builder.Services.AddScoped<ChatService>();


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
