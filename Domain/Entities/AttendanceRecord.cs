namespace Attendance.Domain.Entities;

public class AttendanceRecord
{
    public int AttendanceId { get; set; }
    public int UserId { get; set; }             // the student (foreign key)
    public DateTime Date { get; set; }
    public string Status { get; set; }          // Present, Absent or Late
    public string Course { get; set; }
    public string RecordedBy { get; set; }      // name of the faculty or admin

    public User User { get; set; }
}