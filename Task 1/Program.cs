namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //two objects of student
            Student student = new Student();
            Student student2 = new Student();

            //assigning different value

            student.Name = "Nischaya Rai";
            student.Age = 22;
            student.Address = "Kathmandu, Nepal";

            student2.Name = "Manab Karki";
            student2.Age = 22;
            student2.Address = "Lalitpur, Nepal";

            //displaying value
            Console.WriteLine("Student Details:");
            Console.WriteLine($"Name: {student.Name}");
            Console.WriteLine($"Age: {student.Age}");
            Console.WriteLine($"Address:{student.Address}");
            Console.WriteLine($"SchoolName:{Student.SchoolName}");//static field accessing

            Console.WriteLine("\nStudent 2 Details:");
            Console.WriteLine($"Name: {student2.Name}");
            Console.WriteLine($"Age: {student2.Age}");
            Console.WriteLine($"Address:{student2.Address}");
            Console.WriteLine($"SchoolName:{Student.SchoolName}");//static field accessing


        }

        
    }
}
