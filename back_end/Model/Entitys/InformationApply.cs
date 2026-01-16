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
    [Table("INFORMATION_APPLY_TTOA", Schema = "SCHEDULE")]
    [SugarTable("INFORMATION_APPLY_TTOA", "SCHEDULE")]
    public class InformationApply
    {
        [Column("INFO_APPLY_ID")]
        [SugarColumn(ColumnName = "INFO_APPLY_ID")]
        [Required]
        [StringLength(10)]
        public string InfoApplyId { get; set; }

        [Column("APPLICANT_ID")]
        [SugarColumn(ColumnName = "APPLICANT_ID")]
        [Required]
        [StringLength(10)]
        public string ApplicantId { get; set; }

        [Column("APPLY_TIME")]
        [SugarColumn(ColumnName = "APPLY_TIME")]
        [Required]
        public DateTime ApplyTime { get; set; } = DateTime.Now;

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
        [StringLength(4000)]
        public string Content { get; set; }

        [Column("APPLY_COMMENT")]
        [SugarColumn(ColumnName = "APPLY_COMMENT")]
        [StringLength(255)]
        public string ApplyComment { get; set; }

        [Column("REVIEW_TIME")]
        [SugarColumn(ColumnName = "REVIEW_TIME")]
        public DateTime? ReviewTime { get; set; } = DateTime.Now;

        [Column("REVIEW_COMMENTS")]
        [SugarColumn(ColumnName = "REVIEW_COMMENTS")]
        [StringLength(255)]
        public string? ReviewContents { get; set; } = "  ";

        [Column("FINAL_DECISION")]
        [SugarColumn(ColumnName = "FINAL_DECISION")]
        [Required]
        [StringLength(1)]
        public string? FinalDecision { get; set; } = "P"; // P-待审核, Y-已通过, R-已拒绝

        [Column("REVIEW_ID")]
        [SugarColumn(ColumnName = "REVIEW_ID")]
        [StringLength(10)]
        public string? ReviewId { get; set; }
    }
}
