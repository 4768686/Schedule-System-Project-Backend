using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Model.Entitys
{
    public class Users
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "ID",ColumnDataType ="VARCHAR2(10)")] // 显式指定字段名
        public string? Id { get; set; }

        [SugarColumn(ColumnName = "NAME", ColumnDataType = "VARCHAR2(30)")]
        public string? Name { get; set; }

        [SugarColumn(ColumnName = "NICKNAME", ColumnDataType = "VARCHAR2(20)")]
        public string? NickName { get; set; }

        [SugarColumn(ColumnName = "PASSWORDHASH", ColumnDataType = "VARCHAR2(200)")]
        public string? PasswordHash { get; set; }

        [SugarColumn(ColumnName = "SALT",ColumnDataType = "VARCHAR2(200)")]
        public string? Salt { get; set; }

        [SugarColumn(ColumnName = "USERTYPE")]
        public int UserType { get; set; }

        [SugarColumn(ColumnName = "EMAIL" ,IsNullable =true, ColumnDataType = "VARCHAR2(50)")]
        public string? Email { get; set; }
        [SugarColumn(ColumnName = "VERIFICATION",IsNullable =true, ColumnDataType = "VARCHAR2(10)")]
        public string? Verification { get;set; }
        [SugarColumn(ColumnName = "CREATE_TIME", IsNullable = true, ColumnDataType = "INTEGER")]
        public long CreateTime { get;set; }

    }
}
