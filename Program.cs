using IvyeCollegeSchedule.Models;
using IvyeCollegeSchedule.Repositories;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Проверка JSON-хранилища (Этап 3) ===\n");

// Инициализируем репозитории
IScheduleRepository scheduleRepo = new JsonScheduleRepository("Data/schedule.json");
IDirectoryRepository directoryRepo = new JsonDirectoryRepository("Data/directory.json");

// 1. Читаем справочник Ивьевского колледжа
var directory = await directoryRepo.GetDirectoryAsync();
Console.WriteLine($"Групп в directory.json: {directory.Groups.Count}");
Console.WriteLine($"Аудиторий в directory.json: {directory.Classrooms.Count}");

// 2. Читаем текущее расписание (при первом запуске пусто, при втором — останутся записи с прошлого запуска!)
var existingLessons = await scheduleRepo.GetAllAsync();
Console.WriteLine($"Занятий в schedule.json до добавления: {existingLessons.Count}");

// 3. Добавляем новое тестовое занятие и сохраняем на диск
var newLesson = new ScheduleItem
{
    DayOfWeek = DayOfWeekShort.Пн,
    LessonNumber = existingLessons.Count + 1,
    GroupName = "26 хэв",
    Type = LessonType.Theory,
    Subject = "Химия",
    Classroom = "403"
};
await scheduleRepo.AddAsync(newLesson);

var updatedLessons = await scheduleRepo.GetAllAsync();
Console.WriteLine($"Занятий в schedule.json после добавления: {updatedLessons.Count}");
foreach (var item in updatedLessons)
{
    Console.WriteLine($" - {item.DayOfWeek}, {item.LessonNumber} пара | {item.GroupName} | {item.Subject} (ауд. {item.Classroom})");
}
