using System;

class Student
{
    private string name;
    private int rollNumber;
    private double marks;


    public Student()
    {
        name = "Unknown";
        rollNumber = 0;
        marks = 0.0;
    }
    public Student(string name, int rollNumber)
    {
        this.name = name;
        this.rollNumber = rollNumber;
        this.marks = 0.0; 
    }
    public Student(string name, int rollNumber, double marks)
    {
        this.name = name;
        this.rollNumber = rollNumber;
        this.marks = marks;
    }

    
    public void DisplayData()
    {
        Console.WriteLine("Student Name: " + name);
        Console.WriteLine("Roll Number : " + rollNumber);
        Console.WriteLine("Marks       : " + marks);
        Console.WriteLine("---------------------------");
    }
}

class Program
{
    static void Main(string[] args)
    {
        
        Student s1 = new Student();
        s1.DisplayData();

       
        Student s2 = new Student("Rahul", 101);
        s2.DisplayData();

        
        Student s3 = new Student("Priya", 102, 89.5);
        s3.DisplayData();

        Console.ReadLine();
    }
}

