using IvyeCollegeSchedule.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Тестирование моделей УО «Ивьевский государственный колледж» ===\n");

// 1. Создание тестового справочника колледжа
var directory = new CollegeDirectory
{
    Groups = new Dictionary<string, List<string>>
    {
        ["26 хэв"] = new List<string> { "Химия", "Математика", "ФКиЗ" },
        ["63тр"] = new List<string> { "ПДД", "Устройство КТ, СМ", "Физика" }
    },
    Classrooms = new Dictionary<string, List<string>>
    {
        ["403"] = new List<string> { "Биология", "Химия" },
        ["201"] = new List<string> { "ОБД", "ПДД", "ПОДД" }
    }
};

Console.WriteLine($"Загружено групп в справочнике: {directory.Groups.Count}");
Console.WriteLine($"Загружено аудиторий в справочнике: {directory.Classrooms.Count}\n");

// 2. Создание тестовых объектов расписания (ScheduleItem)
var testLessons = new List<ScheduleItem>
{
    new ScheduleItem
    {
        DayOfWeek = DayOfWeekShort.Пн,
        LessonNumber = 1,
        GroupName = "26 хэв",
        Type = LessonType.Theory,
        Subject = "Химия",
        Classroom = "403"
    },
    new ScheduleItem
    {
        DayOfWeek = DayOfWeekShort.Пн,
        LessonNumber = 2,
        GroupName = "63тр",
        Type = LessonType.Theory,
        Subject = "ПДД",
        Classroom = "201"
    },
    new ScheduleItem
    {
        DayOfWeek = DayOfWeekShort.Вт,
        LessonNumber = 1,
        GroupName = "63тр",
        Type = LessonType.PracticalTraining,
        Subject = "ПО",
        Classroom = null
    }
};

// 3. Вывод созданных объектов в консоль
Console.WriteLine("Созданные пункты расписания:");
foreach (var lesson in testLessons)
{
    string typeText = lesson.Type == LessonType.Theory ? "Теория (Главный корпус)" : "Производственное (Мастерские)";
    string roomText = lesson.Classroom ?? "Без номера кабинета";

    Console.WriteLine($"[ID: {lesson.Id}] {lesson.DayOfWeek}, {lesson.LessonNumber} урок | Группа: {lesson.GroupName} | {typeText} | Предмет: {lesson.Subject} | Ауд.: {roomText}");
}
