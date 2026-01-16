using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

[SugarTable("IS_STUDENT", "SCHEDULE")]
public class IsStudent
{
    [SugarColumn(ColumnName = "STUDENT_ID", IsPrimaryKey = true)]
    public string StudentId { get; set; } // 学生ID

    [SugarColumn(ColumnName = "INSTRUCTOR_ID")]
    public string InstructorId { get; set; } // 导师ID

    [SugarColumn(ColumnName = "STATUS", SqlParameterDbType = System.Data.DbType.AnsiString)]
    public string Status { get; set; } // 选导师状态
}
