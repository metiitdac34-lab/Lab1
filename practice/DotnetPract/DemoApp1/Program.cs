public class Program
{
   public static void Main(string[] args)
    {
        var obj = new ORM();
        var filteredEnum = obj.employeeEnumerable().Where(e => e.Salary > 10000);
        filteredEnum = obj.employeeQueryable().Where(e => e.Salary > 10000);

        var orderedObj = from f in filteredEnum
                         orderby f.Salary descending
                         select f;
        foreach(var emp in orderedObj)
        {
            Console.WriteLine($"{emp.Name} : {emp.Salary}");
        }
        

    }
}