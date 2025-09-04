using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_3
{
    internal class Student
    {
        
        private int rollNo;
        private string name;
        private float marks;

       
        public int RollNo
        {
            get { return rollNo; }
            set { rollNo = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public float Marks
        {
            get { return marks; }
            set { marks = value; }
        }

      
        public Student()
        {
            rollNo = 0;
            name = "Unknown";
            marks = 0.0f;
        }

       
        public Student(int r, string n, float m)
        {
            rollNo = r;
            name = n;
            marks = m;
        }

        
        public void DisplayInfo()
        {
            Console.WriteLine("Student Details:");
            Console.WriteLine("Roll No: " + rollNo);
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Marks: " + marks);
        }
    }

   
    class Test1Student
    {
        static void Main(string[] args)
        {
            
            Student s1 = new Student();
            s1.DisplayInfo();

            Console.WriteLine();

            
            Student s2 = new Student(101, "Vishva", 87.5f);
            s2.DisplayInfo();

            Console.WriteLine();

          
            s2.Marks = 91.0f;
            Console.WriteLine("Updated Marks of " + s2.Name + ": " + s2.Marks);

            Console.ReadLine();
        }
    }
}
