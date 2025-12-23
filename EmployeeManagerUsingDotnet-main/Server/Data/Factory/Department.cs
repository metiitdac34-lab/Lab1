namespace Server.Data.Factory;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Dept")]
public class Department
{
     [Column("deptno")]
    public int Deptno {get; set;}
     [Column("dname")]
    public string? Dname {get; set;}
     [Column("loc")]
    public string? Location{get; set;}
}