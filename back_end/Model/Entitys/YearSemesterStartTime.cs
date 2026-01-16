using SqlSugar;

namespace Model.Entitys
{
    [SugarTable("YEAR_SEMESTER_STARTTIME", "SCHEDULE")]
    public class YearSemesterStartTime  // 确保类是 public
    {
        [SugarColumn(ColumnName = "YEAR", IsPrimaryKey = true)]
        public string Year { get; set; }

        [SugarColumn(ColumnName = "SEMESTER")]
        public string Semester { get; set; }
        [SugarColumn(ColumnName = "START_DATE")]
        public DateTime StartTime { get; set; }
    }
}