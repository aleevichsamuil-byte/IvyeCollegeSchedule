using IvyeCollegeSchedule.Models;

namespace IvyeCollegeSchedule.Repositories
{
    // Интерфейс репозитория расписания занятий (паттерн Repository)
    public interface IScheduleRepository
    {
        // Получить полный список всех занятий из хранилища
        Task<List<ScheduleItem>> GetAllAsync();

        // Найти одно занятие по его уникальному идентификатору
        Task<ScheduleItem?> GetByIdAsync(Guid id);

        // Добавить новую запись в расписание
        Task AddAsync(ScheduleItem item);

        // Обновить существующую запись в расписании
        Task UpdateAsync(ScheduleItem item);

        // Удалить запись из расписания по идентификатору
        Task DeleteAsync(Guid id);
    }
}