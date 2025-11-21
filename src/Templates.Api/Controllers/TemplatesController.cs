using Microsoft.AspNetCore.Mvc;
using Templates.Api.DTO;
using Templates.Api.Entities;
using Templates.Api.Services.Interfaces;

namespace Templates.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TemplatesController : ControllerBase
    {
        private readonly ITemplatesServices _templatesServices;

        public TemplatesController(ITemplatesServices templatesServices)
        {
            _templatesServices = templatesServices;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTemplateById(int id)
        {
            var template = await _templatesServices.GetByIdAsync(id);
            return template == null ? NotFound() : Ok(template);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTemplate([FromBody] Template template)
        {
            try
            {
                var createdTemplate = await _templatesServices.CreateAsync(template);
                return CreatedAtAction(nameof(GetTemplateById), new { id = createdTemplate.Id }, createdTemplate);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTemplate(int id, [FromBody] Template template)
        {
            var result = await _templatesServices.UpdateAsync(id, template);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTemplate(int id)
        {
            var result = await _templatesServices.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTemplates()
        {
            var templates = await _templatesServices.GetAllAsync();
            return Ok(templates);
        }

        [HttpGet("{templateId}/compile/{userId}")]
        public async Task<IActionResult> CompileTemplate(int templateId, int userId)
        {
            try
            {
                var result = await _templatesServices.CompileAsync(templateId, userId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred");
            }
        }

        [HttpPost("{id}/compile/{userId}/html")]
        public async Task<IActionResult> CompileHtml(int id, int userId, [FromBody] CompileHtmlTemplateDTO request)
        {
            try
            {
                var html = await _templatesServices.CompileHtmlAsync(id, userId, request.CustomCss);
                return Content(html, "text/html");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred");
            }
        }
    }
}
