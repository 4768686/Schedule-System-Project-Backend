using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entitys
{
    [SugarTable("CLASSROOM", "SCHEDULE")]
    public class Classroom
    {
        [SugarColumn(ColumnName = "BUILDING_ID")]
        public string? BuildingId { get; set; }
        [SugarColumn(ColumnName = "CLASSROOM_ID")]
        public string ClassroomId { get; set; }


        [SugarColumn(ColumnName = "ROOM_NUMBER")]
        public string RoomNumber { get; set; }

        public int Capacity { get; set; }

        public string? Type { get; set; } // 如：普通教室/实验室/会议室

    }
}
