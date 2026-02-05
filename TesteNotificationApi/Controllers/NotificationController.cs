using Microsoft.AspNetCore.Mvc;
using TesteNotificationApi.Entity.Dto.RequestDto;
using TesteNotificationApi.Services;

namespace TesteNotificationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly NotificationService _notificationService;

        public NotificationController(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        public IActionResult GetAllNotifications()
        {
            var notifications = _notificationService.GetAllNotifications();
            return Ok(notifications);
        }

        [HttpGet("{id}")]
        public IActionResult GetNotificationById(int id)
        {
            var notification = _notificationService.GetNotificationById(id);
            if (notification == null) return NotFound();
            return Ok(notification);
        }

        [HttpGet("unread")]
        public IActionResult GetUnreadNotifications()
        {
            var notifications = _notificationService.GetUnreadNotifications();
            return Ok(notifications);
        }

        [HttpGet("markasread/{id}")]
        public IActionResult MarkAsRead(int id)
        {
            var result = _notificationService.MarkAsRead(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPost]
        public IActionResult CreateNotification([FromBody] NotificationRequestDto request)
        {
            var notification = _notificationService.CreateNotificarion(request.Title, request.Message);
            return CreatedAtAction(nameof(GetNotificationById), new { id = notification.Id }, notification);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateNotification(int id, [FromBody] NotificationRequestDto request)
        {
            var notification = _notificationService.GetNotificationById(id);
            if (notification == null) return NotFound();
            notification.Title = request.Title;
            notification.Message = request.Message;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteNotification(int id)
        {
            var result = _notificationService.DeleteNotification(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
