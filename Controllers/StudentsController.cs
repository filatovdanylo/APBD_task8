using APBD_task8.DTOs;
using APBD_task8.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace APBD_task8.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentsService _studentService;

        public StudentsController(IStudentsService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("{id:int}/dashboard")]
        public async Task<IActionResult> GetStudentDashboardById(int id)
        {
            try
            {
                var dashboard = await _studentService.GetStudentDashboardAsync(id);

                return Ok(dashboard);
            } 
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }  
    }
}
