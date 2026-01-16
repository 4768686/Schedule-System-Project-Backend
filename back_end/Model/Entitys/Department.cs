using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace Model.Entitys
{
    public class Department
    {
        [SugarColumn(ColumnName = "DEPT_ID")]//部门编号
        public string State { get; set; } =null!;

        [SugarColumn(ColumnName = "NAME")]// 部门名称
        public string Name { get; set; } = null!;

        [SugarColumn(ColumnName = "BUILDING_ID")]//部门所在大楼名称
        public string BuildingID { get; set; } = null!;
    }
}
