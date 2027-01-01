using IvyeCollegeSchedule.Models;
using IvyeCollegeSchedule.Repositories;

namespace IvyeCollegeSchedule.Services
{
    // Реализация сервиса управления расписанием (содержит всю бизнес-логику колледжа)
    public class ScheduleService : IScheduleService
    {
        private readonly IScheduleRepository _scheduleRepository;
        private readonly IDirectoryRepository _directoryRepository;

        // Внедрение репозиториев расписания и справочника через конструктор (Dependency Injection)
        public ScheduleService(IScheduleRepository scheduleRepository, IDirectoryRepository directoryRepository)
        {
            _scheduleRepository = scheduleRepository;
            _directoryRepository = directoryRepository;
        }

        // Получение расписания с необязательной фильтрацией по группе и дню недели (Пн–Пт) и сортировкой по парам
        public async Task<List<ScheduleItem>> GetScheduleAsync(string? groupName = null, DayOfWeekShort? dayOfWeek = null)
        {
            var items = await _scheduleRepository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(groupName))
                items = items.Where(x => x.GroupName.Equals(groupName, StringComparison.OrdinalIgnoreCase)).ToList();

            if (dayOfWeek.HasValue)
                items = items.Where(x => x.DayOfWeek == dayOfWeek.Value).ToList();

            return items.OrderBy(x => x.DayOfWeek).ThenBy(x => x.LessonNumber).ToList();
        }

        // Поиск одного занятия по уникальному идентификатору
        public async Task<ScheduleItem?> GetByIdAsync(Guid id) =>
            await _scheduleRepository.GetByIdAsync(id);

        // Создание нового занятия с полной проверкой правил колледжа
        public async Task<ScheduleItem> CreateLessonAsync(ScheduleItem item)
        {
            await ValidateAndNormalizeLessonAsync(item);
            item.Id = Guid.NewGuid();
            await _scheduleRepository.AddAsync(item);
            return item;
        }

        // Редактирование существующего занятия с повторной проверкой правил
        public async Task<bool> UpdateLessonAsync(Guid id, ScheduleItem item)
        {
            var existing = await _scheduleRepository.GetByIdAsync(id);
            if (existing == null) return false;

            await ValidateAndNormalizeLessonAsync(item, excludeId: id);
            item.Id = id;
            await _scheduleRepository.UpdateAsync(item);
            return true;
        }

        // Оперативная замена в расписании: сохраняет день, пару и группу, меняя вид обучения, предмет и кабинет
        public async Task<bool> ReplaceLessonAsync(Guid id, ScheduleItem replacement)
        {
            var existing = await _scheduleRepository.GetByIdAsync(id);
            if (existing == null) return false;

            replacement.Id = id;
            replacement.DayOfWeek = existing.DayOfWeek;
            replacement.LessonNumber = existing.LessonNumber;
            replacement.GroupName = existing.GroupName;

            await ValidateAndNormalizeLessonAsync(replacement, excludeId: id);
            await _scheduleRepository.UpdateAsync(replacement);
            return true;
        }

        // Удаление занятия по идентификатору
        public async Task<bool> DeleteLessonAsync(Guid id)
        {
            var existing = await _scheduleRepository.GetByIdAsync(id);
            if (existing == null) return false;

            await _scheduleRepository.DeleteAsync(id);
            return true;
        }

        // Проверка бизнес-правил УО «Ивьевский государственный колледж» и нормализация данных занятия
        private async Task ValidateAndNormalizeLessonAsync(ScheduleItem item, Guid? excludeId = null)
        {
            if (item.LessonNumber < 1 || item.LessonNumber > 5)
                throw new ArgumentException("Номер пары должен быть от 1 до 5.");

            var directory = await _directoryRepository.GetDirectoryAsync();

            // 1. Проверяем существование учебной группы в справочнике
            if (!directory.Groups.ContainsKey(item.GroupName))
                throw new ArgumentException($"Группа '{item.GroupName}' не найдена в справочнике колледжа.");

            // 2. Разделяем правила для Производственного обучения (ПО) и Теоретического обучения
            if (item.Type == LessonType.PracticalTraining)
            {
                // В мастерских кабинет не указывается, а предмет всегда записывается как "ПО"
                item.Subject = "ПО";
                item.Classroom = null;
            }
            else
            {
                // Проверяем, входит ли выбранный предмет в учебный план группы
                if (!directory.Groups[item.GroupName].Contains(item.Subject))
                    throw new ArgumentException($"Предмет '{item.Subject}' не входит в учебный план группы '{item.GroupName}'.");

                // Проверяем существование аудитории в главном корпусе
                if (string.IsNullOrWhiteSpace(item.Classroom) || !directory.Classrooms.ContainsKey(item.Classroom))
                    throw new ArgumentException($"Аудитория '{item.Classroom}' не найдена в главном корпусе.");

                // Проверяем, разрешён ли этот предмет в данной аудитории
                if (!directory.Classrooms[item.Classroom].Contains(item.Subject))
                    throw new ArgumentException($"В аудитории '{item.Classroom}' запрещено проводить предмет '{item.Subject}'.");
            }

            // 3. Проверяем накладки по времени (занятость группы или аудитории в этот день на этой паре)
            var allLessons = await _scheduleRepository.GetAllAsync();
            var conflict = allLessons.FirstOrDefault(x =>
                x.Id != excludeId &&
                x.DayOfWeek == item.DayOfWeek &&
                x.LessonNumber == item.LessonNumber &&
                (x.GroupName.Equals(item.GroupName, StringComparison.OrdinalIgnoreCase) ||
                 (!string.IsNullOrEmpty(item.Classroom) && x.Classroom == item.Classroom)));

            if (conflict != null)
                throw new InvalidOperationException($"Накладка по времени: группа '{item.GroupName}' или аудитория '{item.Classroom}' уже заняты в {item.DayOfWeek} на {item.LessonNumber}-й паре.");
        }
    }
}
