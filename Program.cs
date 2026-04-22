var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = false; // automatyczny 400 dla [ApiController]
    });

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();