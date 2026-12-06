public abstract class Employee
{
    string Name {get ;set; } = string.Empty;
    public double baseSalary {get; set;}
    public Employee(string N, double B)
    {
        Name = N;
        baseSalary = B;
    }
    public string GetName()
    {
        return Name;
    }
    public double GetBaseSalary()
    {
        return baseSalary;
    }
    public abstract double  GetSalary();
    public string TOstring()
    {
        return "Text";
    } 



}