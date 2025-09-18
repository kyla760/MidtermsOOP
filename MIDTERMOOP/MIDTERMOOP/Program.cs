using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        LinkedList students = new LinkedList();
        int choice;

        do
        {
            Console.WriteLine("--- Student Record Management ---");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Delete Student by ID");
            Console.WriteLine("3. Search Student by ID");
            Console.WriteLine("4. Update Student");
            Console.WriteLine("5. Display All Students");
            Console.WriteLine("6. Exit");
            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 6)
            {
                PauseAndClear("Invalid input!");
                continue;
            }

            Console.Clear();

            switch (choice)
            {
                case 1:
                    Student s = CreateStudent(students);
                    if (s != null)
                    {
                        int subChoice;
                        while (true)
                        {
                            Console.WriteLine("Insert where?");
                            Console.WriteLine("1. Beginning");
                            Console.WriteLine("2. End");
                            Console.WriteLine("3. Specific Position");
                            Console.Write("Enter your choice: ");

                            if (int.TryParse(Console.ReadLine(), out subChoice) && (subChoice == 1 || subChoice == 2 || subChoice == 3))
                                break;

                            Console.WriteLine("Invalid input!");
                        }

                        if (subChoice == 1)
                            students.InsertStudent(s, 1);
                        else if (subChoice == 2)
                            students.InsertStudent(s, 0);
                        else
                        {
                            int pos = ReadIntOnly("Position");
                            students.InsertStudent(s, pos);
                        }

                        PauseAndClear("Student added successfully!");
                    }
                    else
                    {
                        PauseAndClear("Failed to add student!");
                    }
                    break;

                case 2:
                    int delId = ReadIntOnly("ID to delete");
                    Student delStudent = students.SearchById(delId);
                    if (delStudent != null)
                    {
                        students.DeleteStudent(delId);
                        PauseAndClear("Student deleted successfully!");
                    }
                    else
                    {
                        PauseAndClear("Student not found!");
                    }
                    break;

                case 3:
                    int searchId = ReadIntOnly("ID to search");
                    Student found = students.SearchById(searchId);
                    if (found != null)
                    {
                        found.Display();
                        PauseAndClear("Student found!");
                    }
                    else
                    {
                        PauseAndClear("Student not found!");
                    }
                    break;

                case 4:
                    int updId = ReadIntOnly("ID to update");
                    Student toUpdate = students.SearchById(updId);

                    if (toUpdate == null)
                    {
                        PauseAndClear("Student not found! Update aborted.");
                        break;
                    }

                    string newName = ReadLettersOnly("New Name");
                    string newCourse = ReadLettersOnly("New Course");
                    int newYear = ReadIntOnly("Year Level (1-5)");
                    double newGpa = ReadDoubleOnly("GPA (1.0-5.0)");

                    students.UpdateStudent(updId, newName, newCourse, newYear, newGpa);
                    PauseAndClear("Student updated successfully!");
                    break;

                case 5:
                    students.DisplayAll();
                    PauseAndClear("Display completed.");
                    break;

                case 6:
                    Console.WriteLine("Exiting...");
                    break;
            }

        } while (choice != 6);
    }

    static void PauseAndClear(string message)
    {
        Console.WriteLine($"\n{message}");
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
        Console.Clear();
    }

    static Student CreateStudent(LinkedList list)
    {
        int id;
        while (true)
        {
            Console.Write("Enter ID: ");
            if (int.TryParse(Console.ReadLine(), out id))
            {
                if (list.SearchById(id) != null)
                {
                    Console.WriteLine("ID already exists!");
                    continue;
                }
                break;
            }
            Console.WriteLine("Invalid input!");
        }

        string name = ReadLettersOnly("Name");
        string course = ReadLettersOnly("Course");
        int year = ReadIntOnly("Year Level (1-5)");
        double gpa = ReadDoubleOnly("GPA (1.0-5.0)");

        return new Student { Id = id, Name = name, Course = course, YearLevel = year, GPA = gpa };
    }

    static string ReadLettersOnly(string fieldName)
    {
        string input;
        while (true)
        {
            Console.Write($"Enter {fieldName}: ");
            input = Console.ReadLine();
            if (Regex.IsMatch(input, @"^[a-zA-Z\s]+$"))
                return input;

            Console.WriteLine("Invalid input!");
        }
    }

    static int ReadIntOnly(string fieldName)
    {
        int num;
        while (true)
        {
            Console.Write($"Enter {fieldName}: ");
            if (int.TryParse(Console.ReadLine(), out num))
            {
                if (fieldName.Contains("Year") && (num < 1 || num > 5))
                {
                    Console.WriteLine("Year Level must be between 1 and 5!");
                    continue;
                }
                return num;
            }
            Console.WriteLine("Invalid input!");
        }
    }

    static double ReadDoubleOnly(string fieldName)
    {
        double num;
        while (true)
        {
            Console.Write($"Enter {fieldName}: ");
            if (double.TryParse(Console.ReadLine(), out num))
            {
                if (fieldName.Contains("GPA") && (num < 1.0 || num > 5.0))
                {
                    Console.WriteLine("GPA must be between 1.0 and 5.0!");
                    continue;
                }
                return num;
            }
            Console.WriteLine("Invalid input!");
        }
    }
}
