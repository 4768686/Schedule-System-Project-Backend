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
    [Table("INFORMATION", Schema = "SCHEDULE")]
    [SugarTable("INFORMATION", "SCHEDULE")]
    public class Information
    {
        [Column("INFO_ID")]
        [SugarColumn(ColumnName = "INFO_ID")]
        [Required]
        [StringLength(10)]
        public string InfoId { get; set; }

        [Column("TYPES")]
        [SugarColumn(ColumnName = "TYPES")]
        [Required]
        [StringLength(20)]
        public string Types { get; set; }

        [Column("TITLE")]
        [SugarColumn(ColumnName = "TITLE")]
        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Column("CONTENT")]
        [SugarColumn(ColumnName = "CONTENT")]
        [Required]
        [StringLength(4000)]
        public string Content { get; set; }

        [Column("PUBLISH_TIME")]
        [SugarColumn(ColumnName = "PUBLISH_TIME")]
        [Required]
        public DateTime PublishTime { get; set; } = DateTime.Now;
    }
 }
