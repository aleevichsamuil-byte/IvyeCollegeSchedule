namespace IvyeCollegeSchedule.Models
{
    // Модель нормативно-справочной базы колледжа
    public class CollegeDirectory
    {
        // Словарь групп: ключ — шифр группы ("26 хэв"), значение — список изучаемых теоретических предметов
        public Dictionary<string, List<string>> Groups { get; set; } = new();

        // Словарь аудиторий: ключ — номер кабинета ("101"), значение — список разрешённых для него предметов
        public Dictionary<string, List<string>> Classrooms { get; set; } = new();
    }
}