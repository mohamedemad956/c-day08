using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8
{
    internal class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Grade { get; set; }
        public Student(int Id, string Name, double Grade)
        {
            this.Id = Id;
            this.Name = Name;
            this.Grade = Grade;
        }
        public Student(Student s)
        {
            Id = s.Id;
            Name = s.Name;
            this.Grade = s.Grade;

        }
        public override string ToString()
        {
            return $"Student Id = {Id} ,Student Name = {Name} ,Student Grade ={Grade},address ={GetHashCode()} ";
        }
    }
}
