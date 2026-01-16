using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

[SugarTable("INSTRUCTOR_SELECTION", "SCHEDULE")]
public class InstructorSelection
{
    [SugarColumn(ColumnName = "SELECTION_ID", IsPrimaryKey = true)]
    public string SelectionId { get; set; } // 选导师时间段ID，主键

    [SugarColumn(ColumnName = "BEGIN_TIME")]
    public DateTime BeginTime { get; set; } // 选导师开始时间

    [SugarColumn(ColumnName = "END_TIME")]
    public DateTime EndTime { get; set; } // 选导师结束时间

    [SugarColumn(ColumnName = "INFORMATION", SqlParameterDbType = System.Data.DbType.AnsiString)]
    public string Information { get; set; } // 选导师说明信息
}