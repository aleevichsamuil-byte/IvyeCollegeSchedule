using Microsoft.AspNetCore.Mvc;
using IvyeCollegeSchedule.Services;

namespace IvyeCollegeSchedule.Controllers
{
    // Контроллер REST API для управления справочником колледжа (группы, аудитории, предметы)
    [ApiController]
    [Route("api/[controller]")]
    public class DirectoryController : ControllerBase
    {
        private readonly IDirectoryService _directoryService;

        // Внедрение сервиса справочника через конструктор
        public DirectoryController(IDirectoryService directoryService)
        {
            _directoryService = directoryService;
        }

        // GET /api/directory - получить весь справочник колледжа
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var directory = await _directoryService.GetDirectoryAsync();
            return Ok(directory);
        }

        // GET /api/directory/groups/{groupName} - получить предметы конкретной группы
        [HttpGet("groups/{groupName}")]
        public async Task<IActionResult> GetGroupSubjects(string groupName)
        {
            var directory = await _directoryService.GetDirectoryAsync();
            if (!directory.Groups.TryGetValue(groupName, out var subjects))
                return NotFound(new { message = $"Группа '{groupName}' не найдена." });

            return Ok(subjects);
        }

        // POST /api/directory/groups/{groupName} - добавить новую учебную группу
        [HttpPost("groups/{groupName}")]
        public async Task<IActionResult> AddGroup(string groupName, [FromBody] List<string>? subjects)
        {
            try
            {
                await _directoryService.AddGroupAsync(groupName, subjects);
                return CreatedAtAction(nameof(GetGroupSubjects), new { groupName }, subjects ?? new List<string>());
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT /api/directory/groups/{groupName} - обновить список предметов группы
        [HttpPut("groups/{groupName}")]
        public async Task<IActionResult> UpdateGroup(string groupName, [FromBody] List<string> subjects)
        {
            try
            {
                await _directoryService.UpdateGroupSubjectsAsync(groupName, subjects);
                return Ok(new { groupName, subjects });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE /api/directory/groups/{groupName} - удалить учебную группу
        [HttpDelete("groups/{groupName}")]
        public async Task<IActionResult> DeleteGroup(string groupName)
        {
            try
            {
                await _directoryService.DeleteGroupAsync(groupName);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                // Нельзя удалить группу, если она уже используется в расписании (409 Conflict)
                return Conflict(new { message = ex.Message });
            }
        }

        // POST /api/directory/groups/{groupName}/subjects - привязать предмет к группе
        [HttpPost("groups/{groupName}/subjects")]
        public async Task<IActionResult> AddSubjectToGroup(string groupName, [FromBody] string subject)
        {
            try
            {
                await _directoryService.AddSubjectToGroupAsync(groupName, subject);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE /api/directory/groups/{groupName}/subjects/{subject} - удалить предмет из группы
        [HttpDelete("groups/{groupName}/subjects/{subject}")]
        public async Task<IActionResult> RemoveSubjectFromGroup(string groupName, string subject)
        {
            await _directoryService.RemoveSubjectFromGroupAsync(groupName, subject);
            return NoContent();
        }

        // GET /api/directory/classrooms/{classroomNumber} - получить предметы конкретной аудитории
        [HttpGet("classrooms/{classroomNumber}")]
        public async Task<IActionResult> GetClassroomSubjects(string classroomNumber)
        {
            var directory = await _directoryService.GetDirectoryAsync();
            if (!directory.Classrooms.TryGetValue(classroomNumber, out var subjects))
                return NotFound(new { message = $"Аудитория '{classroomNumber}' не найдена." });

            return Ok(subjects);
        }

        // POST /api/directory/classrooms/{classroomNumber} - добавить новую аудиторию
        [HttpPost("classrooms/{classroomNumber}")]
        public async Task<IActionResult> AddClassroom(string classroomNumber, [FromBody] List<string>? subjects)
        {
            try
            {
                await _directoryService.AddClassroomAsync(classroomNumber, subjects);
                return CreatedAtAction(nameof(GetClassroomSubjects), new { classroomNumber }, subjects ?? new List<string>());
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT /api/directory/classrooms/{classroomNumber} - обновить список предметов аудитории
        [HttpPut("classrooms/{classroomNumber}")]
        public async Task<IActionResult> UpdateClassroom(string classroomNumber, [FromBody] List<string> subjects)
        {
            try
            {
                await _directoryService.UpdateClassroomSubjectsAsync(classroomNumber, subjects);
                return Ok(new { classroomNumber, subjects });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE /api/directory/classrooms/{classroomNumber} - удалить аудиторию
        [HttpDelete("classrooms/{classroomNumber}")]
        public async Task<IActionResult> DeleteClassroom(string classroomNumber)
        {
            try
            {
                await _directoryService.DeleteClassroomAsync(classroomNumber);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // POST /api/directory/classrooms/{classroomNumber}/subjects - сопоставить предмет с аудиторией
        [HttpPost("classrooms/{classroomNumber}/subjects")]
        public async Task<IActionResult> AddSubjectToClassroom(string classroomNumber, [FromBody] string subject)
        {
            try
            {
                await _directoryService.AddSubjectToClassroomAsync(classroomNumber, subject);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE /api/directory/classrooms/{classroomNumber}/subjects/{subject} - отвязать предмет от аудитории
        [HttpDelete("classrooms/{classroomNumber}/subjects/{subject}")]
        public async Task<IActionResult> RemoveSubjectFromClassroom(string classroomNumber, string subject)
        {
            await _directoryService.RemoveSubjectFromClassroomAsync(classroomNumber, subject);
            return NoContent();
        }
    }
}