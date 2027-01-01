using System.Text.Encodings.Web;
using System.Text.Json;
using IvyeCollegeSchedule.Models;

namespace IvyeCollegeSchedule.Repositories
{
    // Реализация репозитория справочника колледжа на основе JSON-файла
    public class JsonDirectoryRepository : IDirectoryRepository
    {
        // Путь к файлу справочника
        private readonly string _filePath;

        // Семафор для синхронизации чтения и записи файла
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        // Настройки сериализации System.Text.Json
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        // Конструктор репозитория (по умолчанию использует Data/directory.json)
        public JsonDirectoryRepository(string filePath = "Data/directory.json")
        {
            _filePath = filePath;
            EnsureFileExists();
        }

        // Создаёт файл с пустым объектом справочника, если файл отсутствует
        private void EnsureFileExists()
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            if (!File.Exists(_filePath))
            {
                var emptyJson = JsonSerializer.Serialize(new CollegeDirectory(), _jsonOptions);
                File.WriteAllText(_filePath, emptyJson);
            }
        }

        // Просмотр всего справочника (группы, аудитории и предметы)
        public async Task<CollegeDirectory> GetDirectoryAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                return await ReadInternalAsync();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // Добавление новой учебной группы
        public async Task AddGroupAsync(string groupName, List<string>? subjects = null)
        {
            await _semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (!data.Groups.ContainsKey(groupName))
                {
                    data.Groups[groupName] = subjects ?? new List<string>();
                    await WriteInternalAsync(data);
                }
            }
            finally { _semaphore.Release(); }
        }

        // Редактирование полного списка предметов группы
        public async Task UpdateGroupSubjectsAsync(string groupName, List<string> subjects)
        {
            await _semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Groups.ContainsKey(groupName))
                {
                    data.Groups[groupName] = subjects;
                    await WriteInternalAsync(data);
                }
            }
            finally { _semaphore.Release(); }
        }

        // Удаление группы из справочника
        public async Task DeleteGroupAsync(string groupName)
        {
            await _semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Groups.Remove(groupName))
                    await WriteInternalAsync(data);
            }
            finally { _semaphore.Release(); }
        }

        // Добавление новой аудитории
        public async Task AddClassroomAsync(string classroomNumber, List<string>? subjects = null)
        {
            await _semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (!data.Classrooms.ContainsKey(classroomNumber))
                {
                    data.Classrooms[classroomNumber] = subjects ?? new List<string>();
                    await WriteInternalAsync(data);
                }
            }
            finally { _semaphore.Release(); }
        }

        // Редактирование списка разрешённых предметов аудитории
        public async Task UpdateClassroomSubjectsAsync(string classroomNumber, List<string> subjects)
        {
            await _semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Classrooms.ContainsKey(classroomNumber))
                {
                    data.Classrooms[classroomNumber] = subjects;
                    await WriteInternalAsync(data);
                }
            }
            finally { _semaphore.Release(); }
        }

        // Удаление аудитории из справочника
        public async Task DeleteClassroomAsync(string classroomNumber)
        {
            await _semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Classrooms.Remove(classroomNumber))
                    await WriteInternalAsync(data);
            }
            finally { _semaphore.Release(); }
        }

        // Добавление одного предмета в учебный план группы
        public async Task AddSubjectToGroupAsync(string groupName, string subject)
        {
            await _semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Groups.TryGetValue(groupName, out var list) && !list.Contains(subject))
                {
                    list.Add(subject);
                    await WriteInternalAsync(data);
                }
            }
            finally { _semaphore.Release(); }
        }

        // Удаление одного предмета из учебного плана группы
        public async Task RemoveSubjectFromGroupAsync(string groupName, string subject)
        {
            await _semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Groups.TryGetValue(groupName, out var list) && list.Remove(subject))
                    await WriteInternalAsync(data);
            }
            finally { _semaphore.Release(); }
        }

        // Привязка предмета к аудитории главного корпуса
        public async Task AddSubjectToClassroomAsync(string classroomNumber, string subject)
        {
            await _semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Classrooms.TryGetValue(classroomNumber, out var list) && !list.Contains(subject))
                {
                    list.Add(subject);
                    await WriteInternalAsync(data);
                }
            }
            finally { _semaphore.Release(); }
        }

        // Отвязка предмета от аудитории
        public async Task RemoveSubjectFromClassroomAsync(string classroomNumber, string subject)
        {
            await _semaphore.WaitAsync();
            try
            {
                var data = await ReadInternalAsync();
                if (data.Classrooms.TryGetValue(classroomNumber, out var list) && list.Remove(subject))
                    await WriteInternalAsync(data);
            }
            finally { _semaphore.Release(); }
        }

        // Внутренний метод чтения и десериализации справочника из файла
        private async Task<CollegeDirectory> ReadInternalAsync()
        {
            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<CollegeDirectory>(json, _jsonOptions) ?? new CollegeDirectory();
        }

        // Внутренний метод сериализации справочника и записи в файл
        private async Task WriteInternalAsync(CollegeDirectory data)
        {
            var json = JsonSerializer.Serialize(data, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);
        }
    }
}
