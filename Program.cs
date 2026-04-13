using Student2;

public class Program
{
    public static void Main(string[] args)
    {
        // Initialize your StudentManager object
        StudentManager manager = new StudentManager();

       

        // Test the error-handling input feature (from your InputValidator)
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"\n--- Entering student number {i} ---");
            string id = InputValidator.GetValidString("Student ID");
            string name = InputValidator.GetValidString("Student Name");
            double marks = InputValidator.GetValidMarks();

            // Call your AddStudent function
            manager.AddStudent(new Student(id, name, marks));
        }

        // Test the list display feature (from your DisplayAll)
        Console.WriteLine("\n=== STUDENT LIST ===");
        manager.DisplayAll();

        // Test the sorting feature (from your SortByMarksDescending)
        Console.WriteLine("\n=== LIST AFTER SORTING ===");
        manager.SortByMarksDescending();
        manager.DisplayAll();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadLine();
    }
}