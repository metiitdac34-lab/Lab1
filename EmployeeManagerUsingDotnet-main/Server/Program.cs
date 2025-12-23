using Microsoft.EntityFrameworkCore;
using Server.Data.Factory;
using Server.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FactoryDbContext>(options =>
{
    options.UseMySql(
        "server=localhost;port=3306;database=cdac;user=root;password=root",
        new MySqlServerVersion(new Version(8, 0, 32)) 
    );
});


builder.Services.AddGrpc();

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5001, o =>
    {
        o.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2;
    });
});

var app = builder.Build();


app.MapGrpcService<EmployeeManagerService>();
app.MapGrpcService<DepartmentManagerService>();

app.MapGet("/", () => "gRPC Server Running...");

app.Run();
