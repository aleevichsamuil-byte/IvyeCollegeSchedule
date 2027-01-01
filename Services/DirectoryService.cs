using IvyeCollegeSchedule.Models;
using IvyeCollegeSchedule.Repositories;

namespace IvyeCollegeSchedule.Services
{
    // Реализация сервиса управления справочником колледжа (с проверкой корректности и целостности данных)
    public class DirectoryService : IDirectoryService
    {
        private readonly IDirectoryRepository _directoryRepository;
        private readonly IScheduleRepository _scheduleRepository;

        public DirectoryService(IDirectoryRepository directoryRepository, IScheduleRepository scheduleRepository)
        {
            _directoryRepository = directoryRepository;
            _scheduleRepository = scheduleRepository;
        }

        public Task<CollegeDirectory> GetDirectoryAsync() => _directoryRepository.GetDirectoryAsync();

        // Добавление группы с проверкой на пустое название
        public async Task AddGroupAsync(string groupName, List<string>? subjects = null)
        {
            if (string.IsNullOrWhiteSpace(groupName))
                throw new ArgumentException("Название группы не может быть пустым.");

            await _directoryRepository.AddGroupAsync(groupName.Trim(), subjects);
        }

        public async Task UpdateGroupSubjectsAsync(string groupName, List<string> subjects)
        {
            if (string.IsNullOrWhiteSpace(groupName))
                throw new ArgumentException("Название группы не может быть пустым.");

            await _directoryRepository.UpdateGroupSubjectsAsync(groupName.Trim(), subjects);
        }

        // Удаление группы с проверкой, нет ли у неё активных занятий в расписании
        public async Task DeleteGroupAsync(string groupName)
        {
            var lessons = await _scheduleRepository.GetAllAsync();
            if (lessons.Any(x => x.GroupName.Equals(groupName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Нельзя удалить группу '{groupName}', так как для неё составлено расписание.");

            await _directoryRepository.DeleteGroupAsync(groupName);
        }

        // Добавление аудитории с проверкой на пустой номер
        public async Task AddClassroomAsync(string classroomNumber, List<string>? subjects = null)
        {
            if (string.IsNullOrWhiteSpace(classroomNumber))
                throw new ArgumentException("Номер аудитории не может быть пустым.");

            await _directoryRepository.AddClassroomAsync(classroomNumber.Trim(), subjects);
        }

        public async Task UpdateClassroomSubjectsAsync(string classroomNumber, List<string> subjects)
        {
            if (string.IsNullOrWhiteSpace(classroomNumber))
                throw new ArgumentException("Номер аудитории не может быть пустым.");

            await _directoryRepository.UpdateClassroomSubjectsAsync(classroomNumber.Trim(), subjects);
        }

        // Удаление аудитории с проверкой, не занята ли она в текущем расписании
        public async Task DeleteClassroomAsync(string classroomNumber)
        {
            var lessons = await _scheduleRepository.GetAllAsync();
            if (lessons.Any(x => x.Classroom == classroomNumber))
                throw new InvalidOperationException($"Нельзя удалить аудиторию '{classroomNumber}', так как в ней запланированы занятия.");

            await _directoryRepository.DeleteClassroomAsync(classroomNumber);
        }

        public async Task AddSubjectToGroupAsync(string groupName, string subject)
        {
            if (string.IsNullOrWhiteSpace(subject))
                throw new ArgumentException("Название предмета не может быть пустым.");

            await _directoryRepository.AddSubjectToGroupAsync(groupName, subject.Trim());
        }

        public Task RemoveSubjectFromGroupAsync(string groupName, string subject) =>
            _directoryRepository.RemoveSubjectFromGroupAsync(groupName, subject);

        public async Task AddSubjectToClassroomAsync(string classroomNumber, string subject)
        {
            if (string.IsNullOrWhiteSpace(subject))
                throw new ArgumentException("Название предмета не может быть пустым.");

            await _directoryRepository.AddSubjectToClassroomAsync(classroomNumber, subject.Trim());
        }

        public Task RemoveSubjectFromClassroomAsync(string classroomNumber, string subject) =>
            _directoryRepository.RemoveSubjectFromClassroomAsync(classroomNumber, subject);
    }
}
