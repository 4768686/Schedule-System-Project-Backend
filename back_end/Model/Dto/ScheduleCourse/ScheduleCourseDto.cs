using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace Model.Dto.ScheduleCourse
{
    public class ScheduleCourseDto
    {
        [JsonPropertyName("classId")]
        public string ClassId { get; set; } = null!;

        [JsonPropertyName("courseId")]
        public string CourseId { get; set; } = null!;

        [JsonPropertyName("courseName")]
        public string CourseName { get; set; } = null!;

        [JsonPropertyName("teacherName")]
        public string? TeacherName { get; set; }

        [JsonPropertyName("location")]
        public string? Location { get; set; }

        [JsonPropertyName("selectedCount")]
        public int SelectedCount { get; set; }

        [JsonPropertyName("capacity")]
        public int Capacity { get; set; }

        [JsonPropertyName("year")]
        public string Year { get; set; }

        [JsonPropertyName("semester")]
        public string Semester { get; set; }

        // 添加TimeSlots字段
        [JsonPropertyName("timeSlots")]
        public List<string>? TimeSlots { get; set; }
    }
}