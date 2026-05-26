using APBD_task8.DTOs;
using APBD_task8.Exceptions;
using APBD_task8.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace APBD_task8.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubmissionsController : ControllerBase
    {
        private readonly ISubmissionsService _submissionsService;

        public SubmissionsController(ISubmissionsService submissionsService)
        {
            _submissionsService = submissionsService;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetSubmissionById(int id)
        {
            try
            {
                var submission = await _submissionsService.GetSubmissionById(id);

                return Ok(submission);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateSubmission(CreateSubmissionDto submissionDto)
        {
            try
            {
                var submission = await _submissionsService.CreateSubmission(submissionDto);

                return CreatedAtAction(nameof(GetSubmissionById), new { id = submission.SubmissionId }, submission);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ConflictException ex)
            {
                return Conflict(ex.Message);
            }

        }

        [HttpPut("{id:int}/grade")]
        public async Task<IActionResult> GradeSubmission(int id, GradeSubmissionDto grade)
        {
            try
            {
                var submission = await _submissionsService.GradeSubmission(id, grade);

                return Ok(submission);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteSubmissionById(int id)
        {
            try
            {
                await _submissionsService.DeleteSubmission(id);

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
