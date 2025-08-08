using System;

class Program
{
    static void Main(string[] args)
    {
        StudentManager manager = new StudentManager();
        int choice;

        do
        {
            Console.WriteLine("\n--- Student Management System ---");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Display All Students");
            Console.WriteLine("3. Search Student");
            Console.WriteLine("4. Delete Student");
            Console.WriteLine("5. Exit");
            Console.Write("Enter your choice: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    manager.AddStudent();
                    break;
                case 2:
                    manager.DisplayAll();
                    break;
                case 3:
                    manager.SearchStudent();
                    break;
                case 4:
                    manager.DeleteStudent();
                    break;
                case 5:
                    Console.WriteLine("Exiting...");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        } while (choice != 5);
    }
}
