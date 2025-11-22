using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Task_new.DbContex.Task_new.DbContex;
using Task_new.Dtos.Task;
using TaskEntity = Task_new.Models.Task;

namespace Task_new.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly Task_newContex _context;

        public TasksController(Task_newContex context)
        {
            _context = context;
        }

        // GET: /api/tasks/GetByCriteria?title=...&statusId=2

        [HttpGet("GetByCriteria")]
        public IActionResult GetByCriteria([FromQuery]TaskDto taskDto)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim == null)
                {
                    return Unauthorized("UserId missing in token.");
                }

                long userId = long.Parse(userIdClaim);

                var query =
                    from task in _context.Tasks
                    from status in _context.Lookups
                                    .Where(l => l.Id == task.StatusId)
                                    .DefaultIfEmpty()
                    where
                        task.userId == userId &&  
                        (taskDto.Title == null || task.Title.ToUpper().Contains(taskDto.Title.ToUpper())) &&
                        (taskDto.StatusId == null || task.StatusId == taskDto.StatusId)
                    orderby task.Id descending
                    select new TaskDto
                    {
                        Id = task.Id,
                        Title = task.Title,
                        Description = task.Description,
                        FromDate = task.FromDate,
                        ToDate = task.ToDate,
                        StatusId = task.StatusId,
                        StatusName = status.Name,
                        UserId = task.userId
                    };

                return Ok(query.ToList());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("{id:long}")] // GET /api/tasks/5
        public IActionResult GetById(long id)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim == null)
                {
                    return Unauthorized("UserId missing in token.");
                }

                long userId = long.Parse(userIdClaim);

                var result =
                    (from task in _context.Tasks
                     from status in _context.Lookups
                                     .Where(l => l.Id == task.StatusId)
                                     .DefaultIfEmpty()
                     where task.Id == id && task.userId == userId  
                     select new TaskDto
                     {
                         Id = task.Id,
                         Title = task.Title,
                         Description = task.Description,
                         FromDate = task.FromDate,
                         ToDate = task.ToDate,
                         StatusId = task.StatusId,
                         StatusName = status.Name,
                         UserId = task.userId
                     })
                     .FirstOrDefault();

                if (result == null)
                {
                    return NotFound("Task not found.");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }









        [HttpPost("Add")] // POST /api/tasks/Add
        public IActionResult Add([FromBody] AddTaskDto taskDto)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim == null)
                {
                    return Unauthorized("UserId is missing in token.");
                }

                long userId = long.Parse(userIdClaim);

                if (taskDto.FromDate > taskDto.ToDate)
                {
                    return BadRequest("FromDate must be less than or equal to ToDate");
                }

                var statusExists = _context.Lookups.Any(l => l.Id == taskDto.StatusId);
                if (!statusExists)
                {
                    return BadRequest("Invalid StatusId");
                }

                var task = new TaskEntity()
                {
                    Id = 0,
                    Title = taskDto.Title,
                    Description = taskDto.Description,
                    FromDate = taskDto.FromDate,
                    ToDate = taskDto.ToDate,
                    StatusId = taskDto.StatusId,
                    userId = userId  
                };

                _context.Tasks.Add(task);
                _context.SaveChanges();

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPut("Update")] // PUT /api/tasks/Update
        public IActionResult Update([FromBody] UpdateTaskDto taskDto)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim == null)
                {
                    return Unauthorized("UserId is missing in token.");
                }

                long userId = long.Parse(userIdClaim);

                var task = _context.Tasks
                    .FirstOrDefault(t => t.Id == taskDto.Id && t.userId == userId);

                if (task == null)
                {
                    return NotFound("Task not found.");
                }

                if (taskDto.FromDate > taskDto.ToDate)
                {
                    return BadRequest("FromDate must be less than or equal to ToDate");
                }

                var statusExists = _context.Lookups.Any(l => l.Id == taskDto.StatusId);
                if (!statusExists)
                {
                    return BadRequest("Invalid StatusId");
                }

                task.Title = taskDto.Title;
                task.Description = taskDto.Description;
                task.FromDate = taskDto.FromDate;
                task.ToDate = taskDto.ToDate;
                task.StatusId = taskDto.StatusId;

                _context.SaveChanges();

                return Ok("Task updated successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("Delete/{id}")] 
        public IActionResult Delete(long id)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim == null)
                {
                    return Unauthorized("UserId is missing in token.");
                }

                long userId = long.Parse(userIdClaim);

                var task = _context.Tasks
                    .FirstOrDefault(t => t.Id == id && t.userId == userId);

                if (task == null)
                {
                    return NotFound("Task not found.");
                }

                _context.Tasks.Remove(task);
                _context.SaveChanges();

                return Ok("Task deleted successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }

}
