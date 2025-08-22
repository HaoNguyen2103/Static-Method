public class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double MathScore { get; set; }
    public double EngLishScore { get; set; }

    public Student(string name, int age, double mathScore, double englishScore)
    {
        Name = name;
        Age = age;
        MathScore = mathScore;
        EngLishScore = englishScore;
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}, Math Score: {MathScore}, English Score: {EngLishScore}");
    }

}
public class Program
{
    public static void Main(string[] args)
    {
        Student student1 = new Student("John Doe", 20, 85.5, 90.0);
        Student student2 = new Student("Jane Smith", 22, 78.0, 88.5);
        //Console.WriteLine($"Student 1: {student1.Name}, Age: {student1.Age}, Math Score: {student1.MathScore}, English Score: {student1.EngLishScore}");
        //Console.WriteLine($"Student 2: {student2.Name}, Age: {student2.Age}, Math Score: {student2.MathScore}, English Score: {student2.EngLishScore}");
        student1.DisplayInfo();
        student2.DisplayInfo();
    }
}