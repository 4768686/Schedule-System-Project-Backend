using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entitys
{
    [SugarTable("BUILDING", "SCHEDULE")]
    public class Building
    {
        [SugarColumn(ColumnName = "C_ID")]
        public string CId { get; set; }
        [SugarColumn(ColumnName = "BUILDING_ID")]
        public string BuildingId { get; set; }

        public string? Name { get; set; }
    }
}
