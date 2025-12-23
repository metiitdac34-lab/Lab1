using EmployeeService;
namespace ServerApp.Resources;

public class DepartmentManagerApi
{
    public static async Task<IResult> CreateDepartment(DepartmentEntry resource, DepartmentManagerProxy remote, ILogger<DepartmentManagerApi> logging)
    {
        var request = new AddDepartmentRequest
        {
            Deptno = resource.deptno,
            Dname = resource.dname,
            Location = resource.location
        };

        try
        {
            var reply = await remote.AddDepartmentAsync(request);
            logging.LogInformation("Dept added {a}", reply.ConfirmationCode);
            return Results.Ok(resource with{deptno = reply.ConfirmationCode});
            
        }
        catch(Exception e)
        {
             return Results.Problem(e.Message, "createDepartment",500);
        }
    }
}