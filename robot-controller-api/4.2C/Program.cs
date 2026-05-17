using robot_controller_api.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var mode = Environment.GetEnvironmentVariable("PERSISTENCE_MODE") ?? "EF";

if (mode.Equals("ADO", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddScoped<IRobotCommandDataAccess, RobotCommandADO>();
    builder.Services.AddScoped<IMapDataAccess, MapADO>();
}
else if (mode.Equals("FASTMEMBER", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddScoped<IRobotCommandDataAccess, RobotCommandRepository>();
    builder.Services.AddScoped<IMapDataAccess, MapRepository>();
}
else
{
    builder.Services.AddScoped<RobotContext>();
    builder.Services.AddScoped<IRobotCommandDataAccess, RobotCommandEF>();
    builder.Services.AddScoped<IMapDataAccess, MapEF>();
}

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();