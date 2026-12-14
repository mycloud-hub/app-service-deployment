var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Set an app setting ENVIRONMENT on each slot (production / staging)
var slot = Environment.GetEnvironmentVariable("ENVIRONMENT") ?? "local";

const string page = """
<!DOCTYPE html>
<html>
<head>
  <title>Version 1.0</title>
  <style>
    body { font-family: Arial, sans-serif; background: #1e63d6; color: white;
           text-align: center; padding-top: 80px; }
    .box { display: inline-block; background: rgba(255,255,255,0.15);
           padding: 30px 50px; border-radius: 12px; }
    h1 { font-size: 48px; margin: 0 0 10px; }
  </style>
</head>
<body>
  <div class="box">
    <h1>Version 1.0 - BLUE</h1>
    <p>Slot: <b>{{SLOT}}</b></p>
    <p>Features: Home page</p>
  </div>
</body>
</html>
""";

app.MapGet("/", () => Results.Content(page.Replace("{{SLOT}}", slot), "text/html"));
app.MapGet("/health", () => "OK - v1.0");

app.Run();
