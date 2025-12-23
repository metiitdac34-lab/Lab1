global using EmployeeManagerProxy = EmployeeService.EmpManager.EmpManagerClient;
global using DepartmentManagerProxy = EmployeeService.DeptManager.DeptManagerClient;

using ServerApp.Resources;
using Grpc.Net.Client;
using System.Net.Http;


var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5050");


builder.Services.AddSingleton<EmployeeManagerProxy>(sp =>
{
    var channel = GrpcChannel.ForAddress("http://localhost:5001", new GrpcChannelOptions
    {
        HttpHandler = new SocketsHttpHandler
        {
            EnableMultipleHttp2Connections = true
        }
    });
    return new EmployeeManagerProxy(channel);
});

builder.Services.AddSingleton<DepartmentManagerProxy>(sp =>
{
    var channel = GrpcChannel.ForAddress("http://localhost:5001", new GrpcChannelOptions
    {
        HttpHandler = new SocketsHttpHandler
        {
            EnableMultipleHttp2Connections = true
        }
    });
    return new DepartmentManagerProxy(channel);
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()
    );
});

var app = builder.Build();
app.UseCors();

var rest = app.MapGroup("api/emps");
rest.MapGet("/dept/{deptno}", async (int deptno, EmployeeManagerProxy remote, ILogger<EmployeeManagerApi> logger) =>
{
    return await EmployeeManagerApi.ReadEmployees(deptno, remote, logger);
});


rest.MapPost("/addEmployee", async (EmployeeEntry resource, EmployeeManagerProxy remote, ILogger<EmployeeManagerApi> logger) =>
{
    return await EmployeeManagerApi.CreateEmployee(resource, remote, logger);
});

rest.MapGet("/all", (EmployeeManagerProxy remote, ILogger<EmployeeManagerApi> logger) =>
    EmployeeManagerApi.ReadAllEmployees(remote, logger));

rest.MapGet("/{id:int}", (int id, EmployeeManagerProxy remote, ILogger<EmployeeManagerApi> logger) =>
    EmployeeManagerApi.ReadEmployeeById(id, remote, logger));




var rest1 = app.MapGroup("api/depts");
rest1.MapPost("/addDept", async (DepartmentEntry resource, DepartmentManagerProxy client, ILogger<DepartmentManagerApi> logger) =>
{
    return await DepartmentManagerApi.CreateDepartment(resource, client, logger);
});

app.Run();
