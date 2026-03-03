using DBFirstAPI.DTOs;
using DBFirstAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DBFirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BenefitPlanController(IBenefitPlanService benefitPlanService) : ControllerBase
    {
        private readonly IBenefitPlanService _benefitPlanService = benefitPlanService;
        [HttpPost]
        public IActionResult Post(BenefitPlanDTO data)
        {
            try
            {
                var newPlan = _benefitPlanService.Create(data);
                return CreatedAtAction(nameof(Get), new { id = newPlan.Id }, newPlan);
            }
            catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
        }
        [HttpGet]
        public IActionResult Get()
        {
            var response = _benefitPlanService.GetAll();
            return Ok(response);
        }
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var plan = _benefitPlanService.GetById(id);
                if (plan == null)
                {
                    return NotFound();
                }
                return Ok(plan);
            }
            catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
        }
    }
}
