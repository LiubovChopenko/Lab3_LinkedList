using System;

public class Node<T>
{
    public T Data { get; set; }
    public Node<T> Next { get; set; }

    public Node(T data)
    {
        Data = data;
        Next = null;
    }
}

public class SinglyLinkedList<T>
{
    public Node<T> Head { get; private set; }
    public Node<T> Tail { get; private set; }
    public int Count { get; private set; }

    public void Add(T data)
    {
        Node<T> newNode = new Node<T>(data);
        if (Head == null)
        {
            Head = newNode;
            Tail = newNode;
        }
        else
        {
            Tail.Next = newNode;
            Tail = newNode;
        }
        Count++;
    }

    public bool Remove(T data)
    {
        if (Head == null) return false;

        if (Head.Data.Equals(data))
        {
            Head = Head.Next;
            if (Head == null) Tail = null;
            Count--;
            return true;
        }

        Node<T> current = Head;
        while (current.Next != null)
        {
            if (current.Next.Data.Equals(data))
            {
                current.Next = current.Next.Next;
                if (current.Next == null) Tail = current;
                Count--;
                return true;
            }
            current = current.Next;
        }
        return false;
    }

    public bool Search(T data)
    {
        Node<T> current = Head;
        while (current != null)
        {
            if (current.Data.Equals(data)) return true;
            current = current.Next;
        }
        return false;
    }

    public void Print()
    {
        Node<T> current = Head;
        while (current != null)
        {
            Console.Write(current.Data + " -> ");
            current = current.Next;
        }
        Console.WriteLine("null");
    }

    public T RemoveAt(int index)
    {
        if (index < 0 || index >= Count) throw new IndexOutOfRangeException("Індекс поза межами.");

        T data;
        if (index == 0)
        {
            data = Head.Data;
            Head = Head.Next;
            if (Head == null) Tail = null;
        }
        else
        {
            Node<T> current = Head;
            for (int i = 0; i < index - 1; i++) current = current.Next;

            data = current.Next.Data;
            current.Next = current.Next.Next;
            if (current.Next == null) Tail = current;
        }
        Count--;
        return data;
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        SinglyLinkedList<string> students = new SinglyLinkedList<string>();
        SinglyLinkedList<int> tickets = new SinglyLinkedList<int>();

        string[] names = { "Шубіна", "Чопенко", "Бальба", "Гнатюк", "Шевченко" };
        int[] ticketNumbers = { 101, 102, 103, 104, 105 };

        foreach (var name in names) students.Add(name);
        foreach (var t in ticketNumbers) tickets.Add(t);

        Console.WriteLine("Початковий список учнів:");
        students.Print();
        Console.WriteLine("\nПочатковий список білетів:");
        tickets.Print();

        Console.WriteLine("\n--- Перевірка базових методів ---");
        Console.WriteLine($"Пошук 'Чопенко': {students.Search("Чопенко")}");
        Console.WriteLine("Вилучаємо 'Бальба'...");
        students.Remove("Бальба");
        students.Print();

        students.Add("Бальба");

        int k = 3;
        int e = 2;

        Console.WriteLine($"\n--- Розподіл білетів (К={k}, E={e}) ---");
        SolveVariant(students, tickets, k, e);
    }

    public static void SolveVariant(SinglyLinkedList<string> students, SinglyLinkedList<int> tickets, int k, int e)
    {
        int studentIdx = 0;
        int ticketIdx = 0;

        while (students.Count > 0 && tickets.Count > 0)
        {
            studentIdx = (studentIdx + k - 1) % students.Count;
            string selectedStudent = students.RemoveAt(studentIdx);

            ticketIdx = (ticketIdx + e - 1) % tickets.Count;
            int selectedTicket = tickets.RemoveAt(ticketIdx);

            Console.WriteLine($"{selectedStudent} витягнув(ла) білет №{selectedTicket}");
        }

        if (students.Count > 0) Console.WriteLine("Залишились учні без білетів.");
        if (tickets.Count > 0) Console.WriteLine("Залишились зайві білети.");
    }
}