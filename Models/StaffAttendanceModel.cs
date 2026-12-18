using System;
using System.Collections.Generic;

namespace BCTECHERP.Models
{
    public class StaffAttendanceModel
    {
        public int AttendanceID { get; set; }
        public int BranchID { get; set; }
        public int StaffUserID { get; set; }
        public int CourseID { get; set; }
        public string AttendanceDate { get; set; }
        public string TopicCovered { get; set; }
        public int TotalStudents { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public string Remarks { get; set; }
        public bool IsFinalized { get; set; }
        public List<StaffAttendanceDetailModel> Details { get; set; }
    }

    public class StaffAttendanceDetailModel
    {
        public int AttendanceDetailID { get; set; }
        public int AttendanceID { get; set; }
        public int StudentID { get; set; }
        public int AttendanceStatusID { get; set; }
        public string InTime { get; set; }
        public string Remarks { get; set; }
    }

    public class StaffAttendancePrintRow
    {
        public int StudentID { get; set; }
        public string StudentFullName { get; set; }
        public string StudentEnrollmentNo { get; set; }
        public int AttendanceStatusID { get; set; }
        public string InTime { get; set; }
        public string Remarks { get; set; }
    }
}
