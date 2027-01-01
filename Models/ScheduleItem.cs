namespace IvyeCollegeSchedule.Models
{
    // Основная модель одного пункта (пары) в расписании занятий
    public class ScheduleItem
    {
        // Уникальный идентификатор записи в расписании
        public Guid Id { get; set; } = Guid.NewGuid();

        // День недели проведения занятия (Пн–Пт)
        public DayOfWeekShort DayOfWeek { get; set; }

        // Порядковый номер учебной пары (1, 2, 3, 4, 5)
        public int LessonNumber { get; set; }

        // Шифр учебной группы (например, "26 хэв", "63тр")
        public string GroupName { get; set; } = string.Empty;

        // Вид обучения (теория в главном корпусе или производственное обучение)
        public LessonType Type { get; set; }

        // Название учебной дисциплины (для производственного обучения устанавливается "ПО")
        public string Subject { get; set; } = string.Empty;

        // Номер учебной аудитории главного корпуса (для ПО принимает значение null)
        public string? Classroom { get; set; }
    }
}
