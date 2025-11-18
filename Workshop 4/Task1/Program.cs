using Task1;

class Program
{
    static void Main()
    {
        // Create two objects of Student
        Student student1 = new Student();
        Student student2 = new Student();

        // Assign different values for instance fields
        student1.Name = "Niya Rai";
        student1.Age = 20;
        student1.Course = "Computer Science";

        student2.Name = "Nayan Rai";
        student2.Age = 10;
        student2.Course = "Mathematics";

        // Display field values and print static field
        Console.WriteLine("Student 1:");
        Console.WriteLine($"Name: {student1.Name}, Age: {student1.Age}, Course: {student1.Course}");

        Console.WriteLine("\nStudent 2:");
        Console.WriteLine($"Name: {student2.Name}, Age: {student2.Age}, Course: {student2.Course}");

        Console.WriteLine($"\nSchool Name: {Student.SchoolName}");
    }
}