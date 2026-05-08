using System.Net.Http.Headers;
using Microsoft.Extensions.Options;
using SkCo.AgentCopilot.Api.Api.Endpoints;
using SkCo.AgentCopilot.Api.Application.Abstractions;
using SkCo.AgentCopilot.Api.Application.Services;
using SkCo.AgentCopilot.Api.Infrastructure.Configuration;
using SkCo.AgentCopilot.Api.Infrastructure.Ollama;

var builder = WebApplication.CreateBuilder(args);

// --- Options binding ---
builder.Services
    .AddOptions<OllamaOptions>()
    .Bind(builder.Configuration.GetSection(OllamaOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// --- CORS for Angular dev server ---
const string AngularDevPolicy = "AngularDev";
builder.Services.AddCors(options =>
{
    options.AddPolicy(AngularDevPolicy, policy =>
    {
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? ["http://localhost:4200"];

        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// --- Typed HttpClient for Ollama ---
builder.Services.AddHttpClient<IOllamaClient, OllamaClient>((sp, http) =>
{
    var opts = sp.GetRequiredService<IOptions<OllamaOptions>>().Value;
    http.BaseAddress = new Uri(opts.Host);
    http.Timeout = TimeSpan.FromSeconds(opts.TimeoutSeconds);
    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", opts.ApiKey);
});

builder.Services.AddScoped<ICriticalActionsGenerator, CriticalActionsGenerator>();

// --- Swagger / OpenAPI ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(AngularDevPolicy);

app.MapCriticalActions();

app.Run();
