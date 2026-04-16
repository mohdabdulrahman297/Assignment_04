using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_04
{
    public class Student : Entity
    {
        public string Name { get; set; }

        public Student(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}