using DBFirstAPI.DTOs;
using DBFirstAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace DBFirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(IEmployeeService employeeService) : ControllerBase
    {
        private readonly IEmployeeService _employeeService = employeeService;
        [HttpPost]
        public IActionResult Post(EmployeeDTO data)
        {
            EmployeeResponseDTO newEmployee = _employeeService.Create(data);
            return CreatedAtAction(nameof(GetById), new { id = newEmployee.Id }, newEmployee);
        }
        [HttpGet]
        public IActionResult Get()
        {
            var response = _employeeService.GetAll();
            return Ok(response);
        }
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id, [FromQuery] string? options)
        {
            try
            {
                var employee = _employeeService.GetById(id, options);
                if (employee == null)
                {
                    return NotFound();
                }
                return Ok(employee);
            }
            catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
        }
        [HttpPatch("{id:int}")]
        public IActionResult Patch(int id, UpdateEmployeeDTO data)
        {
            try
            {
                var employee = _employeeService.Update(id, data);
                if (employee == null)
                {
                    return NotFound();
                }
                return Ok(employee);
            }
            catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
        }
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _employeeService.Delete(id);
                return NoContent();
            }
            catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
        }
    }
}
