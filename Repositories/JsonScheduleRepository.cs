using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using IvyeCollegeSchedule.Models;

namespace IvyeCollegeSchedule.Repositories
{
    // Реализация репозитория расписания на основе JSON-файла
    public class JsonScheduleRepository : IScheduleRepository
    {
        // Путь к файлу расписания
        private readonly string _filePath;

        // Семафор для потокобезопасного доступа к файлу при одновременных HTTP-запросах
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        // Настройки сериализации System.Text.Json
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,                                         // Красивое форматирование JSON с отступами
            PropertyNameCaseInsensitive = true,                           // Нечувствительность к регистру имён свойств
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,        // Сохранение русских букв без Unicode-экранирования
            Converters = { new JsonStringEnumConverter() }                // Сохранение enum (Пн, Theory) в виде строк
        };

        // Конструктор репозитория (по умолчанию использует Data/schedule.json)
        public JsonScheduleRepository(string filePath = "Data/schedule.json")
        {
            _filePath = filePath;
            EnsureFileExists();
        }

        // Создаёт папку и пустой JSON-массив, если файл ещё не существует
        private void EnsureFileExists()
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            if (!File.Exists(_filePath))
                File.WriteAllText(_filePath, "[]");
        }

        // Асинхронное чтение всего расписания из JSON-файла
        public async Task<List<ScheduleItem>> GetAllAsync()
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

        // Поиск одного пункта расписания по ID
        public async Task<ScheduleItem?> GetByIdAsync(Guid id)
        {
            var items = await GetAllAsync();
            return items.FirstOrDefault(x => x.Id == id);
        }

        // Добавление нового пункта в расписание с сохранением в файл
        public async Task AddAsync(ScheduleItem item)
        {
            await _semaphore.WaitAsync();
            try
            {
                var items = await ReadInternalAsync();
                items.Add(item);
                await WriteInternalAsync(items);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // Редактирование существующего пункта расписания
        public async Task UpdateAsync(ScheduleItem updatedItem)
        {
            await _semaphore.WaitAsync();
            try
            {
                var items = await ReadInternalAsync();
                var index = items.FindIndex(x => x.Id == updatedItem.Id);
                if (index != -1)
                {
                    items[index] = updatedItem;
                    await WriteInternalAsync(items);
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // Удаление пункта расписания по ID
        public async Task DeleteAsync(Guid id)
        {
            await _semaphore.WaitAsync();
            try
            {
                var items = await ReadInternalAsync();
                var removed = items.RemoveAll(x => x.Id == id);
                if (removed > 0)
                {
                    await WriteInternalAsync(items);
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // Внутренний метод чтения и десериализации JSON в список объектов
        private async Task<List<ScheduleItem>> ReadInternalAsync()
        {
            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<ScheduleItem>>(json, _jsonOptions) ?? new List<ScheduleItem>();
        }

        // Внутренний метод сериализации списка объектов в JSON и записи на диск
        private async Task WriteInternalAsync(List<ScheduleItem> items)
        {
            var json = JsonSerializer.Serialize(items, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);
        }
    }
}
