using EmployeeService;
using Grpc.Core;
using Grpc.Core.Utils;
using Microsoft.Extensions.Logging;

namespace ServerApp.Resources;

public class EmployeeManagerApi
{
 
    public static async Task<IResult> ReadEmployees(int deptno, EmployeeManagerProxy remote, ILogger<EmployeeManagerApi> logger)
    {
        var request = new FetchByDeptRequest { Deptno = deptno };
        var employees = new List<EmployeeEntry>();

        try
        {
            using var call = remote.FetchEmployee(request);

            await foreach (var message in call.ResponseStream.ReadAllAsync())
            {
                employees.Add(new EmployeeEntry
                {
                    empno = message.Empno,
                    ename = message.Ename,
                   
                    salary = message.Salary,
                    comm = message.Comm,
                    deptno = message.Deptno
                });
            }

            if (employees.Any())
                return Results.Ok(employees);

            return Results.NotFound();
        }
        catch (RpcException ex)
        {
            logger.LogError("gRPC Error: {0}", ex.Status.Detail);
            return Results.Problem($"gRPC Error: {ex.Status.Detail}", statusCode: 500);
        }
        catch (Exception ex)
        {
            logger.LogError("Server Error: {0}", ex.Message);
            return Results.Problem(ex.Message, statusCode: 500);
        }
    }

    public static async Task<IResult> CreateEmployee(EmployeeEntry resource, EmployeeManagerProxy remote, ILogger<EmployeeManagerApi> logger)
    {
        var request = new AddEmployeeRequest
        {
            Empno = resource.empno,
            Ename = resource.ename,
           
            Salary = resource.salary,
            Comm = resource.comm,
            Deptno = resource.deptno
        };

        try
        {
            var reply = await remote.AddEmployeeAsync(request);
            logger.LogInformation("Employee added with id {id}", reply.ConfirmationCode);

            return Results.Ok(resource with { empno = reply.ConfirmationCode });
        }
        catch (RpcException ex)
        {
            logger.LogError("gRPC Error: {0}", ex.Status.Detail);
            return Results.Problem($"gRPC Error: {ex.Status.Detail}", statusCode: 500);
        }
        catch (Exception ex)
        {
            logger.LogError("Server Error: {0}", ex.Message);
            return Results.Problem(ex.Message, statusCode: 500);
        }
    }


    public static async Task<IResult> ReadAllEmployees(EmployeeManagerProxy remote, ILogger<EmployeeManagerApi> logger)
    {
        try
        {
            var reply = await remote.FetchAllEmployeesAsync(new Empty());
            return Results.Ok(reply.Employees);
        }
        catch (RpcException ex)
        {
            logger.LogError("gRPC Error: {0}", ex.Status.Detail);
            return Results.Problem($"gRPC Error: {ex.Status.Detail}", statusCode: 500);
        }
        catch (Exception ex)
        {
            logger.LogError("Server Error: {0}", ex.Message);
            return Results.Problem(ex.Message, statusCode: 500);
        }
    }

    
    public static async Task<IResult> ReadEmployeeById(int empno, EmployeeManagerProxy remote, ILogger<EmployeeManagerApi> logger)
    {
        try
        {
            var reply = await remote.FetchEmployeeByIdAsync(new EmpByIdRequest { Empno = empno });
            return Results.Ok(reply);
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
        {
            return Results.NotFound();
        }
        catch (RpcException ex)
        {
            logger.LogError("gRPC Error: {0}", ex.Status.Detail);
            return Results.Problem($"gRPC Error: {ex.Status.Detail}", statusCode: 500);
        }
        catch (Exception ex)
        {
            logger.LogError("Server Error: {0}", ex.Message);
            return Results.Problem(ex.Message, statusCode: 500);
        }
    }
}
