using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_3
{
    internal class car
    {
      
        private string brand;
        private int speed;

        
        public void SetBrand(string carBrand)
        {
            brand = carBrand;
            speed = 0;  
        }

       
        public void Start()
        {
            Console.WriteLine($"{brand} is starting...");
        }

        
        public void Accelerate(int increment)
        {
            speed += increment;
            Console.WriteLine($"{brand} is accelerating. Current speed: {speed} km/h");
        }

        
        public void Stop()
        {
            speed = 0;
            Console.WriteLine($"{brand} has stopped.");
        }
    }

    
    class Demo
    {
        static void Main(string[] args)
        {
            
            car car1 = new car();
            car car2 = new car();

           
            car1.SetBrand("BMW");
            car1.Start();
            car1.Accelerate(60);
            car1.Stop();

            Console.WriteLine(); 

            car2.SetBrand("Audi");
            car2.Start();
            car2.Accelerate(80);
            car2.Stop();

            Console.ReadLine();
        }
    }
}
