public class Manager: Employee
{
    double bonus{get; set;}
     public Manager ( double b, string N, double B): base(N,B)
    {
       bonus = b;
    }

    public override double GetSalary()
    {
       return baseSalary +bonus ;
    }
    public override string ToString()
    {
        return  base.ToString() ;
    }
}