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
            var courses = await _coursesService.GetCoursesAsync(activeOnly);

            if (courses == null)
            {
                return NotFound();
            }

            return Ok(courses);
        }


        [HttpGet("{id:int}/assignments")]
        public async Task<IActionResult> GetCourseAssignments(int id, [FromQuery] bool publishedOnly)
        {
            try
            {
                var assignments = await _coursesService.GetCourseAssignmentsAsync(id, publishedOnly);

                return Ok(assignments);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
