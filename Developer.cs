using System.Text.RegularExpressions;

public class Developer : Employee
{
    int Projects {get; set;}
      public Developer (int P, string N, double B): base( N, B)
    {
       Projects = P;
    }
    public int GetProjects()
    {
        return Projects;
    }
    public void SetProjects(int p)
    {
        Projects = p;
    }

    public override double GetSalary()
    {
       return baseSalary = baseSalary + Projects * 100 ;
    }
    public string ToString()
    {
        return base.ToString() ;
    }
}