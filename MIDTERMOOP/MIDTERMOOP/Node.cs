public class Node
{
    public Student Data;
    public Node Next;

    public Node(Student student)
    {
        Data = student;
        Next = null;
    }
}