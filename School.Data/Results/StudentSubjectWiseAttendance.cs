using School.Data.Entities;
using School.Data.Enums;

namespace School.Data.Results
{
    public class StudentSubjectWiseAttendance
    {
        public DateTime Date { get; set; }
        public AttendanceStatus Status { get; set; }
        public string? SubjectName { get; set; }

        public StudentSubjectWiseAttendance(SessionAttendance sessionAttendance, Subject subject)
        {
            Date = sessionAttendance.DateTime;
            Status = sessionAttendance.Attendance;
            SubjectName = subject == null ? string.Empty: subject.Name;
        }
    }

    public class StudentSubjectWiseResult
    {
        public List<StudentSubjectWiseAttendanceSummary>? StudentSubjectAttandence { get; set; }
    }

    public class DateWiseAttendance
    {
        public DateTime Date { get; set; }
        public int Status { get; set; } 
    }

    public class StudentSubjectWiseAttendanceSummary
    {
        public string? SubjectName { get; set; }
        public List<DateWiseAttendance> DateWiseAttendance { get; set; } = new List<DateWiseAttendance>();
    }
}
