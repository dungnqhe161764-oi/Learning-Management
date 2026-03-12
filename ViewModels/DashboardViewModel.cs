namespace PRN222_Project_G5.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalCourses { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalEnrollments { get; set; }
        public Dictionary<string, int> TopCourses { get; set; }
        public Dictionary<string, int> StudentsPerMonth { get; set; }
    }
}