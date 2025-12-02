namespace AppExamenFinal.Models;

public class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Carrer { get; set; }

    public override string ToString()
    {
        return $"{Name} ({Age}) - {Carrer}";
    }
}
