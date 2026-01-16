using SqlSugar;
using System;

namespace Model.Entitys
{
    [SugarTable("CLASS_TIME", TableDescription = "课程时间表")]
    public class Class_Time
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "COURSE_ID")]
        public string CourseId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "CLASS_ID")]
        public string ClassId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "SEMESTER")]
        public string Semester { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "YEAR")]
        public string Year { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_1")]
        public string Week1 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_2")]
        public string Week2 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_3")]
        public string Week3 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_4")]
        public string Week4 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_5")]
        public string Week5 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_6")]
        public string Week6 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_7")]
        public string Week7 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_8")]
        public string Week8 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_9")]
        public string Week9 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_10")]
        public string Week10 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_11")]
        public string Week11 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_12")]
        public string Week12 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_13")]
        public string Week13 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_14")]
        public string Week14 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_15")]
        public string Week15 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_16")]
        public string Week16 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_17")]
        public string Week17 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_18")]
        public string Week18 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_19")]
        public string Week19 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_20")]
        public string Week20 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_21")]
        public string Week21 { get; set; } = null!;
        [SugarColumn(IsPrimaryKey = true, ColumnName = "WEEK_22")]
        public string Week22 { get; set; } = null!;
       
    }
}
