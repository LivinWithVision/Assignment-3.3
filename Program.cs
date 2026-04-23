namespace Assignment_3._3
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Data.Students.Add(new Student() { StudentID = 1234, FirstName = "John", LastName = "Smith", Address = "123 Cookie Street", MonthOfAdmission = Month.January, Grade = Grades.A});
            Data.Students.Add(new Student() { StudentID = 2468, FirstName = "Jane", LastName = "Smith", Address = "456 Corner Street", MonthOfAdmission = Month.June, Grade = Grades.B});
            Application.Run(new Form1());
        }
    }
}