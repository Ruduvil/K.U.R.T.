using Kurt.Website;

var builder = WebApplication.CreateBuilder(args);

// ── Serviços ──────────────────────────────────────────
builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("Smtp"));

builder.Services.AddSingleton<IEmailService, EmailService>();

builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddControllers();

// ── App ───────────────────────────────────────────────
var app = builder.Build();

app.UseCors();
app.UseDefaultFiles();     // serve index.html por defeito
app.UseStaticFiles();      // serve wwwroot/

app.MapControllers();

app.Run();
