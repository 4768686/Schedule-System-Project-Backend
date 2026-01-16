using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entitys
{
    [SugarTable("TIME_SLOT", "SCHEDULE")]
    public class TimeSlot
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "TIME_SLOT_ID")]
        public string TimeSlotId { get; set; } = null!;

        [SugarColumn(ColumnName = "START_TIME")]
        public DateTime StartTime { get; set; }

        [SugarColumn(ColumnName = "END_TIME")]
        public DateTime EndTime { get; set; }

        [SugarColumn(ColumnName = "DAY")]
        public string Day { get; set; } = null!;
    }
}
