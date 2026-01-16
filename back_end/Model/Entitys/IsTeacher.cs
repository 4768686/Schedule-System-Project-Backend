using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

[SugarTable("IS_TEACHER", "SCHEDULE")]
public class IsTeacher
{
    [SugarColumn(ColumnName = "SELECTION_ID", IsPrimaryKey = true)]
    public string SelectionId { get; set; } // 选导师时间段ID，外键

    [SugarColumn(ColumnName = "TEACHER_ID", IsPrimaryKey = true)]
    public string TeacherId { get; set; } // 教师ID，外键

    [SugarColumn(ColumnName = "CAPACITY")]
    public int? Capacity { get; set; }
}