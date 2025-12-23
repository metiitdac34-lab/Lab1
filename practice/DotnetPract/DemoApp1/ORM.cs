public class ORM
{
    List<Employee> employees = new List<Employee>();

    public ORM()
    {
        employees.Add(new Employee(1, "XYZ", 12000));
        employees.Add(new Employee(2, "XYZ", 1300));
        employees.Add(new Employee(3, "XYZ", 42000));
        employees.Add(new Employee(4, "XYZ", 132000));
        employees.Add(new Employee(5, "XYZ", 1000));
        employees.Add(new Employee(6, "XYZ", 2000));
        employees.Add(new Employee(7, "XYZ", 19000));
        employees.Add(new Employee(8, "XYZ", 13000));
        employees.Add(new Employee(9, "XYZ", 100));
    }

    public IEnumerable<Employee> employeeEnumerable()
    {
        return employees.AsEnumerable();
    }

    public IQueryable<Employee> employeeQueryable()
    {
        return employees.AsQueryable();
    }
}