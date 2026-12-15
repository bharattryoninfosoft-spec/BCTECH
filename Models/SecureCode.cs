using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BCTECHERP.Models
{
    public class SecureCode
    {
        public int Schedule_Exam_Id { get; set; }
        public DateTime Exam_schedule_Date { get; set; }
        public int No_Of_Question { get; set; }
        public int Exam_Time { get; set; }
        public int Exam_Total_Marks { get; set; }
        public string course_title { get; set; }
        public string course_image { get; set; }
        public string Practical_Exam_Time { get; set; }
        public string Theory_Exam_Time { get; set; }
        public int SecureCodeNo { get; set; }
    }

}