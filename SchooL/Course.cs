using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchooL
{
    public class Course
    {
        public string CourseName {  get; set; }
        public int Credits {  get; set; }

        public Course(string CourseName, int Credits)
        {
            this.CourseName = CourseName;
            this.Credits = Credits;
        }
        public override string ToString()
        {
            return $"CourseName: {CourseName,-10} | Credits: {Credits}";
        }
    }
}
