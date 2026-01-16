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
    [Table("COURSE", Schema = "SCHEDULE")]
    [SugarTable("COURSE", "SCHEDULE")]
    public class Course
    {
        [Key]
        [Column("COURSE_ID")]
        [SugarColumn(ColumnName = "COURSE_ID")]
        [Required]
        [StringLength(10)]
        public string CourseId { get; set; }

        [Column("NAME")]
        [SugarColumn(ColumnName = "NAME")]
        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Column("IS_SELECT")]
        [SugarColumn(ColumnName = "IS_SELECT")]
        [Required]
        [StringLength(1)]
        public string IsSelect { get; set; } = "N";

        [Column("IS_EXAM")]
        [SugarColumn(ColumnName = "IS_EXAM")]
        [Required]
        [StringLength(1)]
        public string IsExam { get; set; } = "N";

        [Column("INFORMATION")]
        [SugarColumn(ColumnName = "INFORMATION")]
        [StringLength(255)]
        public string? Information { get; set; }

        [Column("CREDITS")]
        [SugarColumn(ColumnName = "CREDITS")]
        [Required]
        [Range(1, 5)]
        public int Credits { get; set; }

        [Column("COURSE_BEGIN_WEEK")]
        [SugarColumn(ColumnName = "COURSE_BEGIN_WEEK")]
        [Required]
        [Range(1, 16)]
        public int CourseBeginWeek { get; set; } = 1;

        [Column("COURSE_END_WEEK")]
        [SugarColumn(ColumnName = "COURSE_END_WEEK")]
        [Required]
        [Range(1, 16)]
        public int CourseEndWeek { get; set; } = 16;

        [Column("first_score_information")]
        [SugarColumn(ColumnName = "first_score_information")]
        [StringLength(255)]
        public string? FirstScoreInformation { get; set; }

        [Column("first_score")]
        [SugarColumn(ColumnName = "first_score")]
        [Range(0, 100)]
        public int? FirstScore { get; set; }

        [Column("second_score_information")]
        [SugarColumn(ColumnName = "second_score_information")]
        [StringLength(255)]
        public string? SecondScoreInformation { get; set; }

        [Column("second_score")]
        [SugarColumn(ColumnName = "second_score")]
        [Range(0, 100)]
        public int? SecondScore { get; set; }

        [Column("third_score_information")]
        [SugarColumn(ColumnName = "third_score_information")]
        [StringLength(255)]
        public string? ThirdScoreInformation { get; set; }

        [Column("third_score")]
        [SugarColumn(ColumnName = "third_score")]
        [Range(0, 100)]
        public int? ThirdScore { get; set; }

        [Column("forth_score_information")]
        [SugarColumn(ColumnName = "forth_score_information")]
        [StringLength(255)]
        public string? ForthScoreInformation { get; set; }

        [Column("forth_score")]
        [SugarColumn(ColumnName = "forth_score")]
        [Range(0, 100)]
        public int? ForthScore { get; set; }

        [Column("TIMES_PER_WEEK")]
        [SugarColumn(ColumnName = "TIMES_PER_WEEK")]
        public int? TimesPerWeek { get; set; }
    }
}
