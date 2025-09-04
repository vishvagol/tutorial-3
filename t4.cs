using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_3
{
    internal class t4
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

        public t4()
        {
            rollNo = 0;
            name = "Unknown";
            marks = 0.0f;
        }

        public t4(int r, string n, float m)
        {
            rollNo = r;
            name = n;
            marks = m;
        }

        public void DisplayInfo()
        {
            Console.WriteLine("Roll No: " + rollNo);
            Console.WriteLine("Name   : " + name);
            Console.WriteLine("Marks  : " + marks);
            
        }
    }

    class TestStudent
    {
        static void Main(string[] args)
        {
            t4[] students = new t4[5];

            students[0] = new t4(1, "Vishva", 91.5f);
            students[1] = new t4(2, "Raj", 82.0f);
            students[2] = new t4(3, "Sneha", 88.3f);
            students[3] = new t4(4, "Amit", 76.5f);
            students[4] = new t4(5, "Kavya", 95.0f);

            Console.WriteLine("Student Details\n");


            foreach (t4 s in students)
            {
                s.DisplayInfo();
            }

            Console.ReadLine();
        }
    }
}