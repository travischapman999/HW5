public class Program
{
	public static void Main()
	{
		List<Student> Class = new List<Student>();
		Teacher teacher1 = new Teacher("Mrs. Miss", Class);
		teacher1.AddStudent(new Student("Bob", 100));
		teacher1.AddStudent(new Student("Charles", 87));
		teacher1.AddStudent(new Student("Kevin", 60));
		teacher1.DisplayStudents(Class);
        Console.WriteLine($"The class got an average score of {teacher1.CalculateAverageGrade(Class)}");
	}
}
public class Student
{
	public string Name { get; set; }
	public int Grade { get; set; }
	public Student(string name, int grade)
	{
		this.Grade = grade;
		this.Name = name;
	}
}
public class Teacher
{
	public string Name { get; set; }
	public List<Student> Students { get; set; }
	public Teacher(string name, List<Student> students)
    {
        this.Name = name;
        this.Students = students;
    }
	public void AddStudent(Student student)
	{
		this.Students.Add(student);
	}
	public void DisplayStudents(List<Student> students)
	{
		foreach (Student student in students)
		{
            Console.Write($"Student name: {student.Name}   ");
            Console.WriteLine($"Score: {student.Grade}");
		}
	}
	public double CalculateAverageGrade(List<Student> students)
	{
		double total = 0;
		double numberOfStudents = 0;
		foreach (Student student in students)
		{
			total += student.Grade;
			numberOfStudents++;
		}
		double average = total / numberOfStudents;
		return average;
	}
}