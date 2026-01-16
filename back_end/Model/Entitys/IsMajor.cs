using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

[SugarTable("IS_MAJOR", "SCHEDULE")]
public class IsMajor
{
    [SugarColumn(ColumnName = "SELECTION_ID", IsPrimaryKey = true)]
    public string SelectionId { get; set; } // 选导师时间段ID，外键

    [SugarColumn(ColumnName = "MAJOR_ID", IsPrimaryKey = true)]
    public string MajorId { get; set; } // 专业ID，外键
}
