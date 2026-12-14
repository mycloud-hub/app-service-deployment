var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Set an app setting ENVIRONMENT on each slot (production / staging)
var slot = Environment.GetEnvironmentVariable("ENVIRONMENT") ?? "local";

const string page = """
<!DOCTYPE html>
<html>
<head>
  <title>Version 2.0</title>
  <style>
    body { font-family: Arial, sans-serif; background: #1a9e55; color: white;
           text-align: center; padding-top: 80px; }
    .box { display: inline-block; background: rgba(255,255,255,0.15);
           padding: 30px 50px; border-radius: 12px; }
    h1 { font-size: 48px; margin: 0 0 10px; }
    .new { background: #ffd400; color: #222; padding: 4px 12px;
           border-radius: 20px; font-weight: bold; }
  </style>
</head>
<body>
  <div class="box">
    <h1>Version 2.0 - GREEN</h1>
    <p>Slot: <b>{{SLOT}}</b></p>
    <p>Features: Home page + <span class="new">NEW</span> /api/info endpoint</p>
    <p><a style="color:white" href="/api/info">Try /api/info</a></p>
  </div>
</body>
</html>
""";

app.MapGet("/", () => Results.Content(page.Replace("{{SLOT}}", slot), "text/html"));
app.MapGet("/health", () => "OK - v2.0");
app.MapGet("/api/info", () => new { version = "2.0", slot, time = DateTime.UtcNow });

app.Run();
