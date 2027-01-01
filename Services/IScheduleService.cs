using IvyeCollegeSchedule.Models;

namespace IvyeCollegeSchedule.Services
{
    // Интерфейс сервиса управления расписанием (паттерн Service Layer)
    public interface IScheduleService
    {
        // Получить расписание с фильтрацией по группе и дню недели
        Task<List<ScheduleItem>> GetScheduleAsync(string? groupName = null, DayOfWeekShort? dayOfWeek = null);

        // Получить занятие по ID
        Task<ScheduleItem?> GetByIdAsync(Guid id);

        // Создать занятие с проверкой правил колледжа
        Task<ScheduleItem> CreateLessonAsync(ScheduleItem item);

        // Редактировать занятие
        Task<bool> UpdateLessonAsync(Guid id, ScheduleItem item);

        // Выполнить замену занятия в расписании
        Task<bool> ReplaceLessonAsync(Guid id, ScheduleItem replacement);

        // Удалить занятие
        Task<bool> DeleteLessonAsync(Guid id);
    }
}
