using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentPicker.Models
{
    public class Student
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Id { get; set; }
        public bool isPresent { get; set; } = true;
        public int wasAsked { get; set; } = 0;

        public override string ToString()
        {
            return $"{Name}; {Surname}; {Id}; {isPresent}; {wasAsked}";
        }
    }
}
