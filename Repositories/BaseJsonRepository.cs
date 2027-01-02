using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace IvyeCollegeSchedule.Repositories
{
    // Абстрактный обобщенный базовый класс для всех JSON-репозиториев
    public abstract class BaseJsonRepository<T> where T : new()
    {
        // Путь к JSON-файлу хранилища
        protected readonly string FilePath;

        // Семафор для потокобезопасной блокировки файла при одновременных HTTP-запросах
        protected readonly SemaphoreSlim Semaphore = new(1, 1);

        // Единые настройки сериализации и десериализации System.Text.Json
        protected readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,                                         // Читаемое форматирование с отступами
            PropertyNameCaseInsensitive = true,                           // Нечувствительность к регистру свойств
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,        // Сохранение русских символов без экранирования
            Converters = { new JsonStringEnumConverter() }                // Сериализация enum (Пн–Пт, Theory) в виде строк
        };

        // Конструктор базового репозитория
        protected BaseJsonRepository(string filePath)
        {
            FilePath = filePath;
            EnsureFileExists();
        }

        // Создаёт директорию и файл с начальным пустым объектом или массивом, если файл отсутствует
        private void EnsureFileExists()
        {
            var directory = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            if (!File.Exists(FilePath))
            {
                var initialJson = JsonSerializer.Serialize(new T(), JsonOptions);
                File.WriteAllText(FilePath, initialJson);
            }
        }

        // Внутренний метод чтения и десериализации JSON-файла (вызывается внутри блокировки Semaphore)
        protected async Task<T> ReadInternalAsync()
        {
            var json = await File.ReadAllTextAsync(FilePath);
            return JsonSerializer.Deserialize<T>(json, JsonOptions) ?? new T();
        }

        // Внутренний метод сериализации и записи данных в JSON-файл (вызывается внутри блокировки Semaphore)
        protected async Task WriteInternalAsync(T data)
        {
            var json = JsonSerializer.Serialize(data, JsonOptions);
            await File.WriteAllTextAsync(FilePath, json);
        }
    }
}
