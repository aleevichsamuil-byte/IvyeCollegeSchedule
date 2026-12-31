namespace IvyeCollegeSchedule.Models
{
    public class CollegeDirectory
    {
        // Ключ: шифр учебной группы ("26 хэв"), Значение: список изучаемых предметов
        public Dictionary<string, List<string>> Groups { get; set; } = new();

        // Ключ: номер аудитории ("101"), Значение: список разрешённых дисциплин
        public Dictionary<string, List<string>> Classrooms { get; set; } = new();
    }
}
