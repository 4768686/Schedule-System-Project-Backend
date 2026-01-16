namespace Model.Dto.Classroom
{
    public class ClassroomQueryReq
    {
        public string? CampusId { get; set; }
        public string? BuildingId { get; set; }
        public string? ClassroomId { get; set; }
        public string? Date { get; set; }
        public string? TimeSlotId { get; set; }
        public string? ClassroomType { get; set; }
    }
}
