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
    [Table("USERS", Schema = "SCHEDULE")]
    [SugarTable("USERS", "SCHEDULE")]
    public class AdministratiorInfo
    {
        [Column("ID")]
        [SugarColumn(ColumnName = "ID")]
        [Required]
        [StringLength(10)]
        public string AdministratiorId { get; set; }

        [Column("NAME")]
        [SugarColumn(ColumnName = "NAME")]
        [Required]
        [StringLength(30)]
        public string AdministratiorName { get; set; }

        [Column("NICKNAME")]
        [SugarColumn(ColumnName = "NICKNAME")]
        [Required]
        [StringLength(20)]
        public string Nickname { get; set; }

        [Column("PASSWORDHASH")]
        [SugarColumn(ColumnName = "PASSWORDHASH")]
        [StringLength(200)]
        public string? Passwordhash { get; set; }

        [Column("SALT")]
        [SugarColumn(ColumnName = "SALT")]
        [StringLength(200)]
        public string? Salt { get; set; }

        [Column("USERTYPE")]
        [SugarColumn(ColumnName = "USERTYPE")]
        [Required]
        public int Admtype { get; set; }

        [Column("EMAIL")]
        [SugarColumn(ColumnName = "EMAIL")]
        [Required]
        [StringLength(50)]
        public string Email { get; set; }

        [Column("VERIFICATION")]
        [SugarColumn(ColumnName = "VERIFICATION")]
        [StringLength(10)]
        public string? Verification { get; set; }

        [Column("CREATE_TIME")]
        [SugarColumn(ColumnName = "CREATE_TIME")]
        public int? CreateTime { get; set; } = 0;
    }
}
