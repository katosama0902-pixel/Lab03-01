using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab03_03
{
    public class Student
    {
        public string StudentID { get; set; }
        public string FullName { get; set; }
        public string Faculty { get; set; }
        public float AverageScore { get; set; }

        public Student() { }

        public Student(string id, string name, string faculty, float score)
        {
            StudentID = id;
            FullName = name;
            Faculty = faculty;
            AverageScore = score;
        }
    }
}
