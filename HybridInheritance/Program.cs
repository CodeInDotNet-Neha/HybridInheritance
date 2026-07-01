using System.Xml.Linq;

Console.WriteLine("Hybrid Inheritance");


#region
Intern intern = new Intern(12, "test", "testmentor");
intern.ShowDetails();
intern.ShowStipend();

FullTimeEmployee fullTimeEmployee = new FullTimeEmployee(13, "test"); 
ContractualEmployee contractualEmployee = new ContractualEmployee(14, "test2"); 

fullTimeEmployee.ShowDetails();
fullTimeEmployee.ShowSalary();
contractualEmployee.ShowDetails();
contractualEmployee.ShowHourlyRate();

#endregion

//parent class 
class Employee
{
    #region properties 
    public int Id { get; set; }
    public string Name { get; set; }
    #endregion

    #region constructor
    public Employee()
    {
        
    }
    public Employee(int id, string name)
    {
        Id = id;
        Name = name;
    }
    #endregion

    #region methods 
    public virtual void ShowDetails()
    {
        Console.WriteLine("Employee Id = "+ Id);
        Console.WriteLine("Employee Name = "+ Name);
    }
    #endregion
}

//interface
interface IIntern
{
    #region properties 
    string MentorName { get; set; }
    #endregion

    #region Method
    void ShowStipend();
    #endregion
}

//Hierarchical - child 1
class FullTimeEmployee : Employee
{
    #region contructor
    public FullTimeEmployee() : base()
    {
        
    }
    public FullTimeEmployee(int id, string name): base(id, name)
    {
        
    }
    #endregion
    #region method
    public override void ShowDetails()
    {
        base.ShowDetails();
    }
    public void ShowSalary()
    {
        Console.WriteLine("9800000");
    }

    #endregion
}

//Hierarchical - child 2 
class ContractualEmployee : Employee
{
    #region contructor
    public ContractualEmployee() : base()
    {
        
    }
    public ContractualEmployee(int id, string name): base(id, name)
    {
        
    }
    #endregion

    #region method
    public override void ShowDetails()
    {
        base.ShowDetails();
    }
    public void ShowHourlyRate()
    {
        Console.WriteLine("Hourly Rate is 5000");
    }
    #endregion
}

//Hybrid - Child class 
class Intern : Employee, IIntern
{
    #region properties
    public string MentorName { get; set; }
    #endregion

    #region constructor
    public Intern(): base()
    {
        
    }
    public Intern(int id, string name, string mentorName): base(id, name)
    {
        MentorName = mentorName;    
    }
    #endregion

    public override void ShowDetails()
    {
        base.ShowDetails();
    }
    public void ShowStipend()
    {
        Console.WriteLine("Stipend is 20000 and Mentor Name = "+ MentorName);
        
    }
}
