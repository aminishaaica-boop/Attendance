namespace Attendance.Application.DTOs;

public class SaveAttendanceDto
{
    public int UserId { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; }      // Present, Absent or Late
    public string Course { get; set; }
}