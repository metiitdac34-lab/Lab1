public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Salary { get; set; }

    public Employee(int id, string n , double sal)
    {
        Id = id;
        Name = n;
        Salary = sal;
    } 
    
}