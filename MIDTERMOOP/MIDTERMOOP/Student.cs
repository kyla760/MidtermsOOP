public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Course { get; set; }
    public int YearLevel { get; set; }
    public double GPA { get; set; }

    public void Display()
    {
        Console.WriteLine($"ID: {Id}, Name: {Name}, Course: {Course}, Year: {YearLevel}, GPA: {GPA:F2}");
    }
}