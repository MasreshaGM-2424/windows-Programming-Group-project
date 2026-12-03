using System;

namespace student
{
    class Student
    {
        String name;
        double CGPA;
        int age;
        String dept;

        public Student(String name, double CGPA, int age, String dept)
        {
            this.name = name;
            this.CGPA = CGPA;
            this.age = age;
            this.dept = dept;
        }

        public String getName()
        {
            return name;
        }

        public String Dispstudinfo()
        {
            return ("Your name: " + this.name +  +
                    this.CGPA +  + this.age + this.dept);
        }

        class Program
        {
            public static void Main(String[] args)
            {
                Student Stud = new Student("Abel", 3.94, 28, "CS");
                Console.WriteLine(Stud.Dispstudinfo());
                Console.ReadKey();
            }
        }
    }
}