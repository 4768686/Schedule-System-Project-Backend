using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace Model.Entitys
{
    [SugarTable("SELECTION_MAJOR", "SCHEDULE")]
    public class SelectionMajor
    {
        [SugarColumn(ColumnName = "SELECTION_ID", IsPrimaryKey = true)]
        public string SelectionId { get; set; } = null!;

        [SugarColumn(ColumnName = "MAJOR_ID", IsPrimaryKey = true)]
        public string MajorId { get; set; } = null!;
    }
}
