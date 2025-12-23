using System.ComponentModel.DataAnnotations.Schema;

namespace Server.Data.Factory
{
    [Table("Employee")]
    public class Employee
    {
        [Column("empno")]
        public int Empno { get; set; }

        [Column("ename")]
        public string Ename { get; set; } = string.Empty;



        [Column("sal")] 
        public decimal Salary { get; set; }

        [Column("comm")]
        public decimal? Comm { get; set; }

        [Column("deptno")]
        public int Deptno { get; set; }
    }
}
