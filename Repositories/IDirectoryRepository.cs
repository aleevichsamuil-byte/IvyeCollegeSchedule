using IvyeCollegeSchedule.Models;

namespace IvyeCollegeSchedule.Repositories
{
    public interface IDirectoryRepository
    {
        Task<CollegeDirectory> GetDirectoryAsync();

        // Управление группами и их предметами
        Task AddGroupAsync(string groupName, List<string>? subjects = null);
        Task UpdateGroupSubjectsAsync(string groupName, List<string> subjects);
        Task DeleteGroupAsync(string groupName);

        // Управление аудиториями и их предметами
        Task AddClassroomAsync(string classroomNumber, List<string>? subjects = null);
        Task UpdateClassroomSubjectsAsync(string classroomNumber, List<string> subjects);
        Task DeleteClassroomAsync(string classroomNumber);

        // Управление отдельными предметами
        Task AddSubjectToGroupAsync(string groupName, string subject);
        Task RemoveSubjectFromGroupAsync(string groupName, string subject);
        Task AddSubjectToClassroomAsync(string classroomNumber, string subject);
        Task RemoveSubjectFromClassroomAsync(string classroomNumber, string subject);
    }
}
