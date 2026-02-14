var builder = WebApplication.CreateBuilder(args);

// Ajoute Swagger pour pouvoir tester l'API visuellement
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Active Swagger même en production pour faciliter vos tests sur OpenShift
app.UseSwagger();
app.UseSwaggerUI();

// L'endpoint d'addition : /add?a=5&b=10
app.MapGet("/add", (int a, int b) => 
{
    return Results.Ok(new { result = a + b, message = "Calcul réussi sur OpenShift !"+DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") });
});

// Endpoint de santé (Health Check) pour OpenShift
app.MapGet("/", () => "L'API d'addition est en ligne !");

app.Run();