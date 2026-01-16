using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace Model.Entitys
{
    [Table("MAJOR", Schema = "SCHEDULE")]
    [SugarTable("MAJOR", "SCHEDULE")]
    public class MajorInfo
    {
        [Column("MAJOR_ID")]
        [SugarColumn(ColumnName = "MAJOR_ID", IsPrimaryKey = true)]
        [Required]
        [StringLength(10)]
        public string MajorId { get; set; }

        [Column("NAME")]
        [SugarColumn(ColumnName = "NAME")]
        [Required]
        [StringLength(50)]
        public string MajorName { get; set; }
    }
}
