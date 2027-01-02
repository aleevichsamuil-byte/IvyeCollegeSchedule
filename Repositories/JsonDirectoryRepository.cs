using IvyeCollegeSchedule.Models;

namespace IvyeCollegeSchedule.Repositories
{
    // Репозиторий справочника колледжа, наследующий общую логику работы с JSON от BaseJsonRepository
    public class JsonDirectoryRepository : BaseJsonRepository<CollegeDirectory>, IDirectoryRepository
    {
        // Передаём путь к файлу справочника в конструктор базового класса
        public JsonDirectoryRepository(string filePath = "Data/directory.json") : base(filePath)
        {
        }

        // Получение полного справочника колледжа (группы, аудитории, предметы)
        public async Task<CollegeDirectory> GetDirectoryAsync()
        {
            await Semaphore.WaitAsync();
            try
            {
                return await ReadInternalAsync();
            }
            finally
            {
                Semaphore.Release();
            }
        }

        // Добавление новой учебной группы
        public async Task AddGroupAsync(string groupName, List<string>? subjects = null)
        {
            await Semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (!data.Groups.ContainsKey(groupName))
                {
                    data.Groups[groupName] = subjects ?? new List<string>();
                    await WriteInternalAsync(data);
                }
            }
            finally
            {
                Semaphore.Release();
            }
        }

        // Редактирование полного списка предметов группы
        public async Task UpdateGroupSubjectsAsync(string groupName, List<string> subjects)
        {
            await Semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Groups.ContainsKey(groupName))
                {
                    data.Groups[groupName] = subjects;
                    await WriteInternalAsync(data);
                }
            }
            finally
            {
                Semaphore.Release();
            }
        }

        // Удаление группы из справочника
        public async Task DeleteGroupAsync(string groupName)
        {
            await Semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Groups.Remove(groupName))
                {
                    await WriteInternalAsync(data);
                }
            }
            finally
            {
                Semaphore.Release();
            }
        }

        // Добавление новой аудитории главного корпуса
        public async Task AddClassroomAsync(string classroomNumber, List<string>? subjects = null)
        {
            await Semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (!data.Classrooms.ContainsKey(classroomNumber))
                {
                    data.Classrooms[classroomNumber] = subjects ?? new List<string>();
                    await WriteInternalAsync(data);
                }
            }
            finally
            {
                Semaphore.Release();
            }
        }

        // Редактирование списка разрешённых предметов аудитории
        public async Task UpdateClassroomSubjectsAsync(string classroomNumber, List<string> subjects)
        {
            await Semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Classrooms.ContainsKey(classroomNumber))
                {
                    data.Classrooms[classroomNumber] = subjects;
                    await WriteInternalAsync(data);
                }
            }
            finally
            {
                Semaphore.Release();
            }
        }

        // Удаление аудитории из справочника
        public async Task DeleteClassroomAsync(string classroomNumber)
        {
            await Semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Classrooms.Remove(classroomNumber))
                {
                    await WriteInternalAsync(data);
                }
            }
            finally
            {
                Semaphore.Release();
            }
        }

        // Добавление одного предмета в учебный план группы
        public async Task AddSubjectToGroupAsync(string groupName, string subject)
        {
            await Semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Groups.TryGetValue(groupName, out var list) && !list.Contains(subject))
                {
                    list.Add(subject);
                    await WriteInternalAsync(data);
                }
            }
            finally
            {
                Semaphore.Release();
            }
        }

        // Удаление одного предмета из учебного плана группы
        public async Task RemoveSubjectFromGroupAsync(string groupName, string subject)
        {
            await Semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Groups.TryGetValue(groupName, out var list) && list.Remove(subject))
                {
                    await WriteInternalAsync(data);
                }
            }
            finally
            {
                Semaphore.Release();
            }
        }

        // Привязка предмета к аудитории главного корпуса
        public async Task AddSubjectToClassroomAsync(string classroomNumber, string subject)
        {
            await Semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Classrooms.TryGetValue(classroomNumber, out var list) && !list.Contains(subject))
                {
                    list.Add(subject);
                    await WriteInternalAsync(data);
                }
            }
            finally
            {
                Semaphore.Release();
            }
        }

        // Отвязка предмета от аудитории
        public async Task RemoveSubjectFromClassroomAsync(string classroomNumber, string subject)
        {
            await Semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Classrooms.TryGetValue(classroomNumber, out var list) && list.Remove(subject))
                {
                    await WriteInternalAsync(data);
                }
            }
            finally
            {
                Semaphore.Release();
            }
        }
    }
}
