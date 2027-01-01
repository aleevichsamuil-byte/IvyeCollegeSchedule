using IvyeCollegeSchedule.Models;

namespace IvyeCollegeSchedule.Services
{
    // Интерфейс сервиса управления справочником колледжа
    public interface IDirectoryService
    {
        Task<CollegeDirectory> GetDirectoryAsync();

        // Операции с группами
        Task AddGroupAsync(string groupName, List<string>? subjects = null);
        Task UpdateGroupSubjectsAsync(string groupName, List<string> subjects);
        Task DeleteGroupAsync(string groupName);

        // Операции с аудиториями
        Task AddClassroomAsync(string classroomNumber, List<string>? subjects = null);
        Task UpdateClassroomSubjectsAsync(string classroomNumber, List<string> subjects);
        Task DeleteClassroomAsync(string classroomNumber);

        // Сопоставление предметов группам и аудиториям
        Task AddSubjectToGroupAsync(string groupName, string subject);
        Task RemoveSubjectFromGroupAsync(string groupName, string subject);
        Task AddSubjectToClassroomAsync(string classroomNumber, string subject);
        Task RemoveSubjectFromClassroomAsync(string classroomNumber, string subject);
    }
}
