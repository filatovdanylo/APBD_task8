using APBD_task8.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APBD_task8.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICoursesService _coursesService;
        public CoursesController(ICoursesService coursesService)
        {
            _coursesService = coursesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCouses([FromQuery] bool activeOnly)
        {
            return Ok(await _coursesService.GetCoursesAsync(activeOnly));
        }


        [HttpGet("{id}/assignments")]
        public async Task<IActionResult> GetCourseAssignments(int id, [FromQuery] bool publishedOnly)
        {
            try
            {
                return Ok(await _coursesService.GetCourseAssignmentsAsync(id, publishedOnly));
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
