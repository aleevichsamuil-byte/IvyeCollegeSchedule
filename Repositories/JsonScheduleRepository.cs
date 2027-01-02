using IvyeCollegeSchedule.Models;

namespace IvyeCollegeSchedule.Repositories
{
    // Репозиторий расписания занятий, наследующий общую логику работы с JSON от BaseJsonRepository
    public class JsonScheduleRepository : BaseJsonRepository<List<ScheduleItem>>, IScheduleRepository
    {
        // Передаём путь к файлу расписания в конструктор базового класса
        public JsonScheduleRepository(string filePath = "Data/schedule.json") : base(filePath)
        {
        }

        // Асинхронное чтение всего расписания
        public async Task<List<ScheduleItem>> GetAllAsync()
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

        // Поиск одного пункта расписания по уникальному идентификатору
        public async Task<ScheduleItem?> GetByIdAsync(Guid id)
        {
            var items = await GetAllAsync();
            return items.FirstOrDefault(x => x.Id == id);
        }

        // Добавление новой записи в расписание
        public async Task AddAsync(ScheduleItem item)
        {
            await Semaphore.WaitAsync();
            try
            {
                var items = await ReadInternalAsync();
                items.Add(item);
                await WriteInternalAsync(items);
            }
            finally
            {
                Semaphore.Release();
            }
        }

        // Обновление существующей записи в расписании
        public async Task UpdateAsync(ScheduleItem updatedItem)
        {
            await Semaphore.WaitAsync();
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
                Semaphore.Release();
            }
        }

        // Удаление записи из расписания по идентификатору
        public async Task DeleteAsync(Guid id)
        {
            await Semaphore.WaitAsync();
            try
            {
                var items = await ReadInternalAsync();
                if (items.RemoveAll(x => x.Id == id) > 0)
                {
                    await WriteInternalAsync(items);
                }
            }
            finally
            {
                Semaphore.Release();
            }
        }
    }
}
