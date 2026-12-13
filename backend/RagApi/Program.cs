using RagApi.Options;
using RagApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<FoundryOptions>(builder.Configuration.GetSection(FoundryOptions.Section));
//AI Services
builder.Services.AddSingleton<FoundryClients>();
builder.Services.AddSingleton<RagAgents>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
