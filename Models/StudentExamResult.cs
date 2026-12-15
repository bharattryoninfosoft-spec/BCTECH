using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BCTECHERP.Models
{
    public class StudentExamResult
    {
        public int student_exam_result_id { get; set; }
        public int Schedule_Exam_Id { get; set; }
        public int student_id { get; set; }
        public int exam_id { get; set; }
        public int practical_exam_mark { get; set; }
        public int theory_exam_mark { get; set; }


        public int Exam_Total_Marks { get; set; }
        public string student_full_name { get; set; }
        public string student_String_En_No { get; set; }
        public int Total_question { get; set; }
        public int attempt_question { get; set; }
        public int not_attempt_question { get; set; }
        public int correct_answer { get; set; }
        public int wrong_answer { get; set; }

        public string textDetails { get; set; }
        public string allStudentExamResultDetails { get; set; }

        //Theory Text Box Id | Ex. txttheoryExam1
        public string practical_exam_student_id { get; set; }

        //Text Box Detail id | Ex. txtTextBoxDetails1
        public string text_Details_student_id { get; set; }

        
        public int Total { get; set; }
        public double Percentage { get; set; }
        public string Result { get; set; }
        public string Grade { get; set; }
        public string ClassR { get; set; }

    }
    public class StudentCourseMoveItem
    {
        public int StudentID { get; set; }
        public int CourseID { get; set; }
    }

    public class StudentExamResultSaveRequest
    {
        public int ScheduleExamId { get; set; }
        public List<StudentExamResultItemDto> Results { get; set; }
    }

    public class StudentExamResultItemDto
    {
        public int ScheduleExamId { get; set; }
        public int StudentID { get; set; }
        public int ExamID { get; set; }
        public decimal TheoryExamMark { get; set; }
        public decimal PracticalExamMark { get; set; }
    }
    public class PracticalFileItemDto
    {
        public string FileUrl { get; set; }
        public string FileName { get; set; }
    }

    public class DownloadAllPracticalFilesRequest
    {
        public string EnrollmentNo { get; set; }
        public List<PracticalFileItemDto> Files { get; set; }
    }
    public class StudentExamSheetViewModel
    {
        public int ExamId { get; set; }
        public string StudentFullName { get; set; }
        public string RegistrationNo { get; set; }
        public string StudentPhoto { get; set; }
        public string CourseTitle { get; set; }
        public string ExamDate { get; set; }
        public string TheoryExamTime { get; set; }
        public string PracticalExamTime { get; set; }
        public List<ExamQuestionItem> Questions { get; set; } = new List<ExamQuestionItem>();
        public List<PracticalSubmissionItem> PracticalFiles { get; set; } = new List<PracticalSubmissionItem>();
    }

    public class ExamQuestionItem
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public int SelectedObjectiveId { get; set; }
        public int CorrectObjectiveId { get; set; }
        public string CorrectOptionLetter { get; set; }
        public string CorrectOptionText { get; set; }
        public List<ExamOptionItem> Options { get; set; } = new List<ExamOptionItem>();
    }

    public class ExamOptionItem
    {
        public int ObjectiveId { get; set; }
        public string OptionLetter { get; set; }
        public string OptionText { get; set; }
        public bool IsSelected { get; set; }
        public bool IsCorrect { get; set; }
    }

    public class PracticalSubmissionItem
    {
        public string FileUrl { get; set; }
        public string FileName { get; set; }
        public string Remark { get; set; }
    }
    public class StudentExamResultPrintItem
    {
        public string student_full_name { get; set; }
        public string student_String_En_No { get; set; }
        public string theory_exam_mark { get; set; }
        public string practical_exam_mark { get; set; }
        public string Total { get; set; }
        public string Percentage { get; set; }
        public string Grade { get; set; }
        public string ClassR { get; set; }
        public string Result { get; set; }
    }
}