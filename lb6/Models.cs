using System;

namespace lb6
{
    [Serializable]
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string SubjectName { get; set; }
        public int Year { get; set; }
        public int Grade { get; set; }
    }

    [Serializable]
    public class Teacher
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string SubjectName { get; set; }
    }

    [Serializable]
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public override string ToString() => Name;
    }
}