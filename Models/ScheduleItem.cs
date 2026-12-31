namespace IvyeCollegeSchedule.Models
{
    public class ScheduleItem
    {
        // Уникальный идентификатор
        public Guid Id { get; set; } = Guid.NewGuid();
        // День недели (Пн, Вт, Ср, Чт, Пт)
        public DayOfWeekShort DayOfWeek { get; set; }           
        // Номер урока (1, 2, 3, 4, 5)
        public int LessonNumber { get; set; }                 
        // Название учебной группы ("26 хэв", "63тр", ...)  
        public string GroupName { get; set; } = string.Empty; 
        // Вид обучения (Theory или PracticalTraining)
        public LessonType Type { get; set; }                 
        // Название предмета или "ПО"  
        public string Subject { get; set; } = string.Empty;  
        // Номер аудитории (null для ПО)
        public string? Classroom { get; set; }                  
    }
}
