// AllInfoRes.cs
namespace Model.Dto.AllInfo
{
    public class AllInfoRes
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string? Gender { get; set; }
        public string? MajorId { get; set; }
        public string? MajorName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int UserType { get; set; }
        public string TypeDetail { get; set; }
        public string UserState
        {
            get
            {
                return UserType switch
                {
                    1 => "学生",
                    2 => "教师",
                    3 => "管理员",
                    _ => "未知"
                };
            }
        }
    }
}