using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Server.Data.Factory;
using EmployeeService;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace Server.Service
{
    public class EmployeeManagerService : EmpManager.EmpManagerBase
    {
        private readonly FactoryDbContext _db;
        private readonly ILogger<EmployeeManagerService> _logger;

        public EmployeeManagerService(FactoryDbContext db, ILogger<EmployeeManagerService> logger)
        {
            _db = db;
            _logger = logger;
        }

       
        public override async Task<AddEmployeeResponse> AddEmployee(AddEmployeeRequest request, ServerCallContext context)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Ename))
                {
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Ename and Job cannot be empty"));
                }

                var empEntity = new Server.Data.Factory.Employee
                {
                    Empno = request.Empno,
                    Ename = request.Ename,
                   
                    Salary = (decimal)request.Salary,
                    Comm = request.Comm > 0 ? (decimal?)request.Comm : null,
                    Deptno = request.Deptno
                };

                _db.Employees.Add(empEntity);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Employee added with id {id}", empEntity.Empno);

                return new AddEmployeeResponse { ConfirmationCode = empEntity.Empno };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding employee {Empno}", request.Empno);
                throw new RpcException(new Status(StatusCode.Internal, "Error adding employee: " + ex.Message));
            }
        }

        public override async Task FetchEmployee(FetchByDeptRequest request, IServerStreamWriter<DeptEmps> responseStream, ServerCallContext context)
        {
            try
            {
                var employees = await _db.Employees
                    .Where(e => e.Deptno == request.Deptno)
                    .ToListAsync();

                foreach (var emp in employees)
                {
                    await responseStream.WriteAsync(new DeptEmps
                    {
                        Empno = emp.Empno,
                        Ename = emp.Ename ?? "",
                       
                        Salary = (double)emp.Salary,
                        Comm = emp.Comm.HasValue ? (double)emp.Comm.Value : 0,
                        Deptno = emp.Deptno
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in FetchEmployee for Deptno {Deptno}", request.Deptno);
                throw new RpcException(new Status(StatusCode.Internal, "Error fetching employees: " + ex.Message));
            }
        }

       
        public override async Task<EmployeeListResponse> FetchAllEmployees(Empty request, ServerCallContext context)
        {
            try
            {
                var employees = await _db.Employees.ToListAsync();

                var response = new EmployeeListResponse();
                response.Employees.AddRange(employees.Select(emp => new DeptEmps
                {
                    Empno = emp.Empno,
                    Ename = emp.Ename ?? "",
               
                    Salary = (double)emp.Salary,
                    Comm = emp.Comm.HasValue ? (double)emp.Comm.Value : 0,
                    Deptno = emp.Deptno
                }));

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all employees");
                throw new RpcException(new Status(StatusCode.Internal, "Error fetching all employees: " + ex.Message));
            }
        }

        public override async Task<DeptEmps> FetchEmployeeById(EmpByIdRequest request, ServerCallContext context)
        {
            try
            {
                var emp = await _db.Employees.FirstOrDefaultAsync(e => e.Empno == request.Empno);
                if (emp == null)
                    throw new RpcException(new Status(StatusCode.NotFound, "Employee not found"));

                return new DeptEmps
                {
                    Empno = emp.Empno,
                    Ename = emp.Ename ?? "",
            
                    Salary = (double)emp.Salary,
                    Comm = emp.Comm.HasValue ? (double)emp.Comm.Value : 0,
                    Deptno = emp.Deptno
                };
            }
            catch (RpcException) 
            { 
                throw; 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching employee {Empno}", request.Empno);
                throw new RpcException(new Status(StatusCode.Internal, "Error fetching employee: " + ex.Message));
            }
        }
    }
}
