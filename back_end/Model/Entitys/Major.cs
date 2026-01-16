using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace Model.Entitys
{
    [SugarTable("MAJOR", "SCHEDULE")]
    public class Major
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "MAJOR_ID")]
        public string MajorId { get; set; } = null!;

        [SugarColumn(ColumnName = "NAME")]
        public string Name { get; set; } = null!;

        [SugarColumn(ColumnName = "EDU_SYS")]
        public int? EduSys { get; set; }

        [SugarColumn(ColumnName = "DEPT_ID")]
        public string? DeptId { get; set; }
    }
}
