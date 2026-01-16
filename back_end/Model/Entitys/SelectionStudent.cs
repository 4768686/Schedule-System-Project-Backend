using SqlSugar;

[SugarTable("SELECTION_STUDENT", "SCHEDULE")]
public class SelectionStudent
{
    [SugarColumn(ColumnName = "STUDENT_ID", IsPrimaryKey = true)]
    public string StudentId { get; set; } = null!;

    [SugarColumn(ColumnName = "COURSE_ID", IsPrimaryKey = true)]
    public string CourseId { get; set; } = null!;

    [SugarColumn(ColumnName = "CLASS_ID")] // 移除 IsPrimaryKey = true
    public string ClassId { get; set; } = null!;

    [SugarColumn(ColumnName = "STATUS", SqlParameterDbType = System.Data.DbType.AnsiString)]
    public string? Status { get; set; } // 状态信息（如C/P/N）
}