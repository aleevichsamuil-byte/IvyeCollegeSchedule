using Microsoft.AspNetCore.Mvc;
using IvyeCollegeSchedule.Models;
using IvyeCollegeSchedule.Services;

namespace IvyeCollegeSchedule.Controllers
{
    // Контроллер REST API для управления расписанием занятий
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;

        // Внедрение сервиса расписания через конструктор
        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        // GET /api/schedule - получить всё расписание (с фильтрацией по группе и дню недели)
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? group, [FromQuery] DayOfWeekShort? day)
        {
            var schedule = await _scheduleService.GetScheduleAsync(group, day);
            return Ok(schedule);
        }

        // GET /api/schedule/{id} - получить один пункт расписания по ID
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _scheduleService.GetByIdAsync(id);
            if (item == null)
                return NotFound(new { message = "Пункт расписания не найден." });

            return Ok(item);
        }

        // POST /api/schedule - добавить новый пункт в расписание
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ScheduleItem item)
        {
            try
            {
                var created = await _scheduleService.CreateLessonAsync(item);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                // Некорректные данные или несоответствие справочнику (400 Bad Request)
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                // Конфликт расписания / накладка по времени (409 Conflict)
                return Conflict(new { message = ex.Message });
            }
        }

        // PUT /api/schedule/{id} - полностью обновить существующий пункт расписания
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ScheduleItem item)
        {
            try
            {
                var updated = await _scheduleService.UpdateLessonAsync(id, item);
                if (!updated)
                    return NotFound(new { message = "Пункт расписания не найден." });

                return Ok(item);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // PUT /api/schedule/{id}/replace - выполнить оперативную замену в расписании
        [HttpPut("{id:guid}/replace")]
        public async Task<IActionResult> Replace(Guid id, [FromBody] ScheduleItem replacement)
        {
            try
            {
                var replaced = await _scheduleService.ReplaceLessonAsync(id, replacement);
                if (!replaced)
                    return NotFound(new { message = "Заменяемое занятие не найдено." });

                return Ok(new { message = "Замена в расписании успешно выполнена." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // DELETE /api/schedule/{id} - удалить пункт расписания
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _scheduleService.DeleteLessonAsync(id);
            if (!deleted)
                return NotFound(new { message = "Пункт расписания не найден." });

            return NoContent();
        }
    }
}