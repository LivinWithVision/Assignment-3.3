using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_3._3
{
    enum Month
    {
        January = 1,
        February,
        March,
        April,
        May, 
        June,
        July,
        August,
        September,
        October, 
        November,
        December
    }
    enum Grades
    {
        A=1,
        B,
        C,
        D,
        F
    }
    internal class Student
    {
        public int StudentID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address {  get; set; }
        public Month MonthOfAdmission { get; set; }
        public Grades Grade { get; set; }

    }
}
