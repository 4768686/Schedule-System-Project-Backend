using System;
using SqlSugar;

namespace Model.Entitys
{
    [SugarTable("SCHEDULE.PHOTOS", TableDescription = "头像照片表")]
    public class Photos
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "ID", ColumnDescription = "id信息")]
        public string Id { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "TYPE", ColumnDescription = "图片所属人类型（教师，学生，其他）")]
        public string Type { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "PHOTO", ColumnDescription = "头像图片数据")]
        public byte[]? Photo { get; set; }
    }
}