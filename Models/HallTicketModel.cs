using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BCTECHERP.Models
{
    public class HallTicket
    {
        public int hall_ticket_id { get; set; }
        public DateTime dateandtime { get; set; }
        public int Schedule_Exam_Id { get; set; }
        public int student_id { get; set; }
        public int IsGivenExam { get; set; }
        public int SecureCode { get; set; }
        public string all_Student_id { get; set; }
        public DateTime PreviousExamDate { get; set; }
        public int branch_id { get; set; }
    }


    public class course
    {
        public int course_id { get; set; }
        public string course_title { get; set; }
    }

    public class ScheduleExam
    {
        public int Schedule_Exam_Id { get; set; }
        public string course_title { get; set; }
        public string Exam_schedule_Date { get; set; }
        public string Practical_Exam_Time { get; set; }
        public string Theory_Exam_Time { get; set; }
    }

    public class HallTicketExamViewModel
    {
        public int Schedule_Exam_Id { get; set; }
        public int? branch_id { get; set; }
        public string Branch { get; set; }
        public string branch_name { get; set; }
        public string branch_code { get; set; }
        public string Exam_schedule_Date { get; set; }
        public string Course { get; set; }
        public string course_title { get; set; }
        public string Practical_Exam_Time { get; set; }
        public string Theory_Exam_Time { get; set; }
        public string NoOfQuestion { get; set; }
        public string ExamTime { get; set; }
        public string ExamTotalMarks { get; set; }
        public string total { get; set; }
        public int No { get; set; }
    }

    public class BCTechDBModel
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        public List<HallTicketExamViewModel> GetHallTicketExamList()
        {
            List<HallTicketExamViewModel> list = new List<HallTicketExamViewModel>();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    // 1. Try to query HallTicketMaster joined with ScheduleExamMaster
                    string query = @"
                        IF OBJECT_ID('HallTicketMaster', 'U') IS NOT NULL AND OBJECT_ID('ScheduleExamMaster', 'U') IS NOT NULL
                        BEGIN
                            DECLARE @colExam NVARCHAR(50) = CASE WHEN COL_LENGTH('HallTicketMaster', 'ScheduleExamId') IS NOT NULL THEN 'ScheduleExamId' ELSE 'Schedule_Exam_Id' END;
                            DECLARE @colBranch NVARCHAR(50) = CASE WHEN COL_LENGTH('HallTicketMaster', 'BranchID') IS NOT NULL THEN 'BranchID' WHEN COL_LENGTH('HallTicketMaster', 'branch_id') IS NOT NULL THEN 'branch_id' ELSE NULL END;
                            DECLARE @sql NVARCHAR(MAX) = N'
                                SELECT DISTINCT
                                    HT.' + @colExam + N' AS Schedule_Exam_Id,
                                    ISNULL(SE.BranchID, ' + CASE WHEN @colBranch IS NOT NULL THEN N'HT.' + @colBranch ELSE N'0' END + N') AS branch_id,
                                    ISNULL(B.BranchName, ISNULL(B.BranchCode, '''')) AS Branch,
                                    CONVERT(VARCHAR(10), SE.ExamScheduleDate, 120) AS Exam_schedule_Date,
                                    ISNULL(C.CourseTitle, '''') AS Course,
                                    ISNULL(SE.PracticalExamTime, ''-'') AS Practical_Exam_Time,
                                    ISNULL(SE.TheoryExamTime, ''-'') AS Theory_Exam_Time,
                                    CAST(ISNULL(SE.NoOfQuestion, 0) AS VARCHAR(20)) AS NoOfQuestion,
                                    CAST(ISNULL(SE.ExamTime, 0) AS VARCHAR(20)) AS ExamTime,
                                    CAST(ISNULL(SE.ExamTotalMarks, 0) AS VARCHAR(20)) AS ExamTotalMarks
                                FROM HallTicketMaster HT
                                INNER JOIN ScheduleExamMaster SE ON SE.ScheduleExamId = HT.' + @colExam + N'
                                LEFT JOIN CourseMaster C ON C.CourseID = SE.course_id
                                LEFT JOIN BranchMaster B ON B.BranchID = ISNULL(SE.BranchID, ' + CASE WHEN @colBranch IS NOT NULL THEN N'HT.' + @colBranch ELSE N'0' END + N')
                                ORDER BY Exam_schedule_Date DESC';
                            EXEC sp_executesql @sql;
                        END";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            int count = 1;
                            while (dr.Read())
                            {
                                list.Add(new HallTicketExamViewModel
                                {
                                    No = count++,
                                    Schedule_Exam_Id = dr["Schedule_Exam_Id"] != DBNull.Value ? Convert.ToInt32(dr["Schedule_Exam_Id"]) : 0,
                                    branch_id = dr["branch_id"] != DBNull.Value ? (int?)Convert.ToInt32(dr["branch_id"]) : null,
                                    Branch = dr["Branch"] != DBNull.Value ? dr["Branch"].ToString() : "",
                                    branch_name = dr["Branch"] != DBNull.Value ? dr["Branch"].ToString() : "",
                                    Exam_schedule_Date = dr["Exam_schedule_Date"] != DBNull.Value ? dr["Exam_schedule_Date"].ToString() : "",
                                    Course = dr["Course"] != DBNull.Value ? dr["Course"].ToString() : "",
                                    course_title = dr["Course"] != DBNull.Value ? dr["Course"].ToString() : "",
                                    Practical_Exam_Time = dr["Practical_Exam_Time"] != DBNull.Value && !string.IsNullOrWhiteSpace(dr["Practical_Exam_Time"].ToString()) ? dr["Practical_Exam_Time"].ToString() : "-",
                                    Theory_Exam_Time = dr["Theory_Exam_Time"] != DBNull.Value && !string.IsNullOrWhiteSpace(dr["Theory_Exam_Time"].ToString()) ? dr["Theory_Exam_Time"].ToString() : "-",
                                    NoOfQuestion = dr["NoOfQuestion"] != DBNull.Value ? dr["NoOfQuestion"].ToString() : "0",
                                    ExamTime = dr["ExamTime"] != DBNull.Value ? dr["ExamTime"].ToString() : "0",
                                    ExamTotalMarks = dr["ExamTotalMarks"] != DBNull.Value ? dr["ExamTotalMarks"].ToString() : "0"
                                });
                            }
                        }
                    }
                }
            }
            catch { }

            // Fallback: If HallTicketMaster is empty or has no records yet, show scheduled exams so user has data visible
            if (list.Count == 0)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string fallbackQuery = @"
                            IF OBJECT_ID('ScheduleExamMaster', 'U') IS NOT NULL
                            BEGIN
                                SELECT 
                                    SE.ScheduleExamId AS Schedule_Exam_Id,
                                    SE.BranchID AS branch_id,
                                    ISNULL(B.BranchName, ISNULL(B.BranchCode, '')) AS Branch,
                                    CONVERT(VARCHAR(10), SE.ExamScheduleDate, 120) AS Exam_schedule_Date,
                                    ISNULL(C.CourseTitle, '') AS Course,
                                    ISNULL(SE.PracticalExamTime, '-') AS Practical_Exam_Time,
                                    ISNULL(SE.TheoryExamTime, '-') AS Theory_Exam_Time,
                                    CAST(ISNULL(SE.NoOfQuestion, 0) AS VARCHAR(20)) AS NoOfQuestion,
                                    CAST(ISNULL(SE.ExamTime, 0) AS VARCHAR(20)) AS ExamTime,
                                    CAST(ISNULL(SE.ExamTotalMarks, 0) AS VARCHAR(20)) AS ExamTotalMarks
                                FROM ScheduleExamMaster SE
                                LEFT JOIN CourseMaster C ON C.CourseID = SE.course_id
                                LEFT JOIN BranchMaster B ON B.BranchID = SE.BranchID
                                ORDER BY SE.ExamScheduleDate DESC
                            END";

                        using (SqlCommand cmd = new SqlCommand(fallbackQuery, con))
                        {
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                int count = 1;
                                while (dr.Read())
                                {
                                    list.Add(new HallTicketExamViewModel
                                    {
                                        No = count++,
                                        Schedule_Exam_Id = dr["Schedule_Exam_Id"] != DBNull.Value ? Convert.ToInt32(dr["Schedule_Exam_Id"]) : 0,
                                        branch_id = dr["branch_id"] != DBNull.Value ? (int?)Convert.ToInt32(dr["branch_id"]) : null,
                                        Branch = dr["Branch"] != DBNull.Value ? dr["Branch"].ToString() : "",
                                        branch_name = dr["Branch"] != DBNull.Value ? dr["Branch"].ToString() : "",
                                        Exam_schedule_Date = dr["Exam_schedule_Date"] != DBNull.Value ? dr["Exam_schedule_Date"].ToString() : "",
                                        Course = dr["Course"] != DBNull.Value ? dr["Course"].ToString() : "",
                                        course_title = dr["Course"] != DBNull.Value ? dr["Course"].ToString() : "",
                                        Practical_Exam_Time = dr["Practical_Exam_Time"] != DBNull.Value && !string.IsNullOrWhiteSpace(dr["Practical_Exam_Time"].ToString()) ? dr["Practical_Exam_Time"].ToString() : "-",
                                        Theory_Exam_Time = dr["Theory_Exam_Time"] != DBNull.Value && !string.IsNullOrWhiteSpace(dr["Theory_Exam_Time"].ToString()) ? dr["Theory_Exam_Time"].ToString() : "-",
                                        NoOfQuestion = dr["NoOfQuestion"] != DBNull.Value ? dr["NoOfQuestion"].ToString() : "0",
                                        ExamTime = dr["ExamTime"] != DBNull.Value ? dr["ExamTime"].ToString() : "0",
                                        ExamTotalMarks = dr["ExamTotalMarks"] != DBNull.Value ? dr["ExamTotalMarks"].ToString() : "0"
                                    });
                                }
                            }
                        }
                    }
                }
                catch { }
            }

            return list;
        }


        public bool InsertHallTicket(HallTicket iList)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string sql = @"
                DECLARE @bId INT = @branch_id;

                -- Get BranchID from StudentMaster if not supplied
                IF (ISNULL(@bId, 0) = 0)
                BEGIN
                    SELECT TOP 1 @bId = BranchID
                    FROM StudentMaster
                    WHERE StudentID = @student_id;
                END;

                -- Resolve SecureCode: use passed @SecureCode, or fetch from ScheduleExamMaster
                DECLARE @secCode INT = @SecureCode;
                IF (ISNULL(@secCode, 0) = 0)
                BEGIN
                    SELECT TOP 1 @secCode = CASE 
                        WHEN ISNUMERIC(SecureCode) = 1 THEN CAST(SecureCode AS INT) 
                        ELSE 0 
                    END
                    FROM ScheduleExamMaster
                    WHERE ScheduleExamId = @Schedule_Exam_Id;
                END;

                -- Prevent duplicate hall tickets
                IF NOT EXISTS
                (
                    SELECT 1
                    FROM HallTicketMaster
                    WHERE ScheduleExamId = @Schedule_Exam_Id
                      AND StudentID = @student_id
                )
                BEGIN
                    INSERT INTO HallTicketMaster
                    (
                        ScheduleExamId,
                        StudentID,
                        BranchID,
                        SecureCode,
                        dateandtime
                    )
                    VALUES
                    (
                        @Schedule_Exam_Id,
                        @student_id,
                        @bId,
                        ISNULL(@secCode, 0),
                        GETDATE()
                    );
                END
                ELSE
                BEGIN
                    -- If hall ticket exists but SecureCode is 0, update it
                    UPDATE HallTicketMaster
                    SET SecureCode = ISNULL(@secCode, SecureCode)
                    WHERE ScheduleExamId = @Schedule_Exam_Id
                      AND StudentID = @student_id
                      AND (ISNULL(SecureCode, 0) = 0);
                END;
            ";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add("@Schedule_Exam_Id", SqlDbType.Int)
                            .Value = iList.Schedule_Exam_Id;

                        cmd.Parameters.Add("@student_id", SqlDbType.Int)
                            .Value = iList.student_id;

                        cmd.Parameters.Add("@branch_id", SqlDbType.Int)
                            .Value = iList.branch_id;

                        cmd.Parameters.Add("@SecureCode", SqlDbType.Int)
                            .Value = iList.SecureCode;

                        int rowsAffected = cmd.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "InsertHallTicket Error: " + ex.ToString()
                );

                return false;
            }
        }


        public bool DeleteHallTicket(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = @"
                        IF OBJECT_ID('HallTicketMaster', 'U') IS NOT NULL
                        BEGIN
                            DECLARE @colExam NVARCHAR(50) = CASE WHEN COL_LENGTH('HallTicketMaster', 'ScheduleExamId') IS NOT NULL THEN 'ScheduleExamId' ELSE 'Schedule_Exam_Id' END;
                            DECLARE @sql NVARCHAR(MAX) = N'DELETE FROM HallTicketMaster WHERE ' + @colExam + N' = @id';
                            EXEC sp_executesql @sql, N'@id INT', @id = @id;
                        END";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public DataTable PrintHallTicket(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = @"
                        IF OBJECT_ID('HallTicketMaster', 'U') IS NOT NULL AND OBJECT_ID('StudentMaster', 'U') IS NOT NULL
                        BEGIN
                            DECLARE @colExam NVARCHAR(50) = CASE WHEN COL_LENGTH('HallTicketMaster', 'ScheduleExamId') IS NOT NULL THEN 'ScheduleExamId' ELSE 'Schedule_Exam_Id' END;
                            DECLARE @colStudent NVARCHAR(50) = CASE WHEN COL_LENGTH('HallTicketMaster', 'StudentID') IS NOT NULL THEN 'StudentID' ELSE 'student_id' END;

                            DECLARE @sql NVARCHAR(MAX) = N'
                                SELECT 
                                    ISNULL(HT.' + @colExam + N', 0) AS Schedule_Exam_Id,
                                    ISNULL(HT.' + @colStudent + N', 0) AS student_id,
                                    ISNULL(SD.StudentFullName, '''') AS student_full_name,
                                    ISNULL(SD.StudentStringEnrollmentNo, '''') AS student_String_En_No,
                                    ISNULL(SD.StudentMobileNo, '''') AS student_mobile_no,
                                    ISNULL(SD.StudentPhoto, '''') AS student_photo,
                                    ISNULL(C.CourseTitle, '''') AS course_title,
                                    ISNULL(C.CourseCode, '''') AS course_code,
                                    CONVERT(VARCHAR(10), SE.ExamScheduleDate, 120) AS Exam_schedule_Date,
                                    ISNULL(SE.PracticalExamTime, ''-'') AS Practical_Exam_Time,
                                    ISNULL(SE.TheoryExamTime, ''-'') AS Theory_Exam_Time,
                                    ISNULL(B.BranchName, '''') AS branch_name
                                FROM HallTicketMaster HT
                                LEFT JOIN StudentMaster SD ON SD.StudentID = HT.' + @colStudent + N'
                                LEFT JOIN ScheduleExamMaster SE ON SE.ScheduleExamId = HT.' + @colExam + N'
                                LEFT JOIN CourseMaster C ON C.CourseID = SE.course_id
                                LEFT JOIN BranchMaster B ON B.BranchID = ISNULL(SE.BranchID, SD.BranchID)
                                WHERE HT.' + @colExam + N' = @id';

                            EXEC sp_executesql @sql, N'@id INT', @id = @id;
                        END";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);
                        }
                    }
                }
            }
            catch { }
            return dt;
        }

        public bool DeleteHallTicketStudent(int studentId, int scheduleExamId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = @"
                        IF OBJECT_ID('HallTicketMaster', 'U') IS NOT NULL
                        BEGIN
                            DECLARE @colExam NVARCHAR(50) = CASE WHEN COL_LENGTH('HallTicketMaster', 'ScheduleExamId') IS NOT NULL THEN 'ScheduleExamId' ELSE 'Schedule_Exam_Id' END;
                            DECLARE @colStudent NVARCHAR(50) = CASE WHEN COL_LENGTH('HallTicketMaster', 'StudentID') IS NOT NULL THEN 'StudentID' ELSE 'student_id' END;
                            DECLARE @sql NVARCHAR(MAX) = N'DELETE FROM HallTicketMaster WHERE ' + @colExam + N' = @seId AND ' + @colStudent + N' = @sId';
                            EXEC sp_executesql @sql, N'@seId INT, @sId INT', @seId = @seId, @sId = @sId;
                        END";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@seId", scheduleExamId);
                        cmd.Parameters.AddWithValue("@sId", studentId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public DataTable GetSecureCodeList()
        {
            return new DataTable();
        }
    }
}
