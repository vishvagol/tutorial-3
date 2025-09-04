using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_3
{
    internal class t7
    {
       
        private string enrolmentNo;
        private string name;

        
        public string EnrolmentNo
        {
            get { return enrolmentNo; }
            set { enrolmentNo = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        
        public t7(string eno, string nm)
        {
            EnrolmentNo = eno;
            Name = nm;
        }

        
        public void ShowInfo()
        {
            Console.WriteLine("Enrolment No: " + EnrolmentNo);
            Console.WriteLine("Name        : " + Name);
        }
    }

    class Test
    {
        static void Main(string[] args)
        {
            
            t7 s1 = new t7("23BCS123", "Vishva");

           
            s1.ShowInfo();

            
            s1.EnrolmentNo = "23BCS456";
            s1.Name = "xyz";

            Console.WriteLine("\nAfter update:");
            Console.WriteLine("Enrolment No: " + s1.EnrolmentNo);
            Console.WriteLine("Name        : " + s1.Name);

            Console.ReadKey();
        }
    }
}