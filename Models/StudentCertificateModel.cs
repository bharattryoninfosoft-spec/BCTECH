using System;

namespace BCTECHERP.Models
{
    public class StudentCertificateViewModel
    {
        public int StudentsCertificateID { get; set; }
        public string DateandTime { get; set; }
        public string CourseCode { get; set; }
        public string CourseTitle { get; set; }
        public string CourseDuration { get; set; }
        public string StudentStringEnrollmentNo { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string StudentFullName { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string StudentAadhar { get; set; }
        public string StudentPhoto { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal TotalObtainMarks { get; set; }
        public decimal TotalTheoryMarks { get; set; }
        public decimal TotalTheoryObtainMarks { get; set; }
        public decimal TotalPracticalMarks { get; set; }
        public decimal TotalPracticalObtainMarks { get; set; }
        public decimal Percentage { get; set; }
        public string Grade { get; set; }
    }

    public class StudentMarksheetPendingModel
    {
        public int StudentExamResultID { get; set; }
        public string ExamScheduleDate { get; set; }
        public string CourseTitle { get; set; }
        public string StudentStringEnrollmentNo { get; set; }
        public string StudentFullName { get; set; }
        public int ExamTotalMarks { get; set; }
        public int PracticalExamMark { get; set; }
        public int TheoryExamMark { get; set; }
    }

    public class StudentExamMarksheetSaveModel
    {
        public int StudentID { get; set; }
        public int CourseID { get; set; }
        public System.Collections.Generic.List<int> RemoveMarksheetIds { get; set; }
        public System.Collections.Generic.List<StudentMarksheetEditItem> Marksheets { get; set; }
    }

    public class StudentMarksheetEditItem
    {
        public int StudentMarksheetID { get; set; }
        public int TotalPracticalExamMark { get; set; }
        public int PracticalExamMark { get; set; }
        public int TotalTheoryExamMark { get; set; }
        public int TheoryExamMark { get; set; }
    }
}
