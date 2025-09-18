
public class LinkedList
{
    private Node head;
    public void InsertStudent(Student student, int position)
    {
        Node newNode = new Node(student);

        if (position == 1 || head == null)
        {
            newNode.Next = head;
            head = newNode;
            Console.WriteLine("Student inserted at beginning.");
            return;
        }

        if (position <= 0)
        {
            Node temp = head;
            while (temp.Next != null)
            {
                temp = temp.Next;
            }
            temp.Next = newNode;
            Console.WriteLine("Student inserted at end.");
            return;
        }

        // Insert at specific position
        Node current = head;
        int count = 1;

        while (current != null && count < position - 1)
        {
            current = current.Next;
            count++;
        }

        if (current == null)
        {
            Console.WriteLine("Position out of range. Adding at end.");
            InsertStudent(student, 0); // fallback to end
        }
        else
        {
            newNode.Next = current.Next;
            current.Next = newNode;
            Console.WriteLine($"Student inserted at position {position}.");
        }
    }

    // Delete student by ID
    public void DeleteStudent(int id)
    {
        if (head == null)
        {
            Console.WriteLine("List is empty.");
            return;
        }

        if (head.Data.Id == id)
        {
            head = head.Next;
            Console.WriteLine($"Student with ID {id} deleted.");
            return;
        }

        Node prev = head;
        Node curr = head.Next;

        while (curr != null && curr.Data.Id != id)
        {
            prev = curr;
            curr = curr.Next;
        }

        if (curr == null)
        {
            Console.WriteLine("Student not found.");
        }
        else
        {
            prev.Next = curr.Next;
            Console.WriteLine($"Student with ID {id} deleted.");
        }
    }

    // Search by ID
    public Student SearchById(int id)
    {
        Node temp = head;
        while (temp != null)
        {
            if (temp.Data.Id == id)
                return temp.Data;
            temp = temp.Next;
        }
        return null;
    }

    // Update student
    public void UpdateStudent(int id, string newName, string newCourse, int newYear, double newGpa)
    {
        Student student = SearchById(id);
        if (student != null)
        {
            student.Name = newName;
            student.Course = newCourse;
            student.YearLevel = newYear;
            student.GPA = newGpa;
            Console.WriteLine("Student updated successfully.");
        }
        else
        {
            Console.WriteLine("Student not found.");
        }
    }

    // Display all students
    public void DisplayAll()
    {
        if (head == null)
        {
            Console.WriteLine("No students in the list.");
            return;
        }

        Node temp = head;
        Console.WriteLine("--- Student Records ---");
        while (temp != null)
        {
            temp.Data.Display();
            temp = temp.Next;
        }
    }
}