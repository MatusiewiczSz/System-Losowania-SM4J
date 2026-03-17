using System.Collections.Generic;

namespace StudentPicker.Models
{
    public class SchoolClass
    {
        public string Name { get; set; }
        public string FilePath { get; set; }
        public List<Student> Students { get; set; } = new List<Student>();

        public SchoolClass(string filePath, List<Student> students)
        {
            FilePath = filePath;
            Students = students;
            Name = System.IO.Path.GetFileNameWithoutExtension(filePath);
        }
    }
}