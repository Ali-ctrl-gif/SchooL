using SchooL;
using System.Reflection;

Course SoftWare = new Course("Programming",5);
Course HardWare = new Course("Mobile",3);
Course Math = new Course("Hendese",4);
Course Languege = new Course("English",2);

Student A = new Student("Ehsan");
Student B = new Student("Mohsen");
Student C = new Student("Amir");

A.Enroll(SoftWare);
A.Enroll(Math);
A.Enroll(HardWare);

B.Enroll(SoftWare);
B.Enroll(Math);
B.Enroll(Languege);

C.Enroll(HardWare);
C.Enroll(Languege);
C.Enroll(Math);

A.ShowCourses();