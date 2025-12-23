using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Server.Data.Factory;
using EmployeeService;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading.Tasks;

namespace Server.Service
{
    public class DepartmentManagerService : DeptManager.DeptManagerBase
    {
        private readonly FactoryDbContext _db;
        private readonly ILogger<DepartmentManagerService> _logger;

        public DepartmentManagerService(FactoryDbContext db, ILogger<DepartmentManagerService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public override async Task<AddDepartmentResponse> AddDepartment(AddDepartmentRequest request, ServerCallContext context)
        {
            var deptEntity = new Department
            {
                Deptno = request.Deptno,
                Dname = request.Dname,
                Location = request.Location
            };

            _db.Departments.Add(deptEntity);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Department added with id {id}", deptEntity.Deptno);

            return new AddDepartmentResponse { ConfirmationCode = deptEntity.Deptno };
        }

        public override async Task<DepartmentListResponse> FetchDepartment(Empty request, ServerCallContext context)
        {
            var departments = await _db.Departments.ToListAsync();
            var response = new DepartmentListResponse();

            response.Dept.AddRange(departments.Select(d => new DeptAll
            {
                Deptno = d.Deptno,
                Dname = d.Dname,
                Location = d.Location
            }));

            return response;
        }
    }
}
