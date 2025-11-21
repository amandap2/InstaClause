using Microsoft.EntityFrameworkCore;
using Templates.Api.Data;
using Templates.Api.Entities;
using Templates.Api.Services.Interfaces;

namespace Templates.Api.Services
{
    public class TemplatesService : ITemplatesServices
    {
        private readonly AppDbContext _context;

        public TemplatesService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Template> CreateAsync(Template template)
        {
            ValidateScribanTemplate(template.Value);

            if (_context.Templates.Any(t => t.Id == template.Id))
            {
                throw new ArgumentException("A template with the same id already exists.");
            }

            _context.Templates.Add(template);
            await _context.SaveChangesAsync();

            return template;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var t = await _context.Templates.FindAsync(id);
            if (t == null)
                return false;

            _context.Templates.Remove(t);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<Template>> GetAllAsync()
        {
            return await _context.Templates.ToListAsync();
        }

        public async Task<Template?> GetByIdAsync(int id)
        {
            return await _context.Templates.FindAsync(id);
        }

        public async Task<bool> UpdateAsync(int id, Template template)
        {
            if (id != template.Id)
                return false;

            ValidateScribanTemplate(template.Value);

            _context.Entry(template).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<string> CompileAsync(int templateId, int userId)
        {
            var template = await _context.Templates.FindAsync(templateId);
            var user = await _context.Users.FindAsync(userId);

            if (template == null)
                throw new KeyNotFoundException("Template not found.");

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            var scribanTemplate = Scriban.Template.Parse(template.Value);

            if (scribanTemplate.HasErrors)
            {
                var msg = string.Join("; ", scribanTemplate.Messages.Select(m => m.Message));
                throw new ArgumentException($"Scriban template error: {msg}");
            }

            var model = new { user };
            try
            {
                var result = await scribanTemplate.RenderAsync(model, member => member.Name);
                return result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Error during template rendering: {ex.Message}");
            }
        }

        public async Task<string> CompileHtmlAsync(int templateId, int userId, string? customCss)
        {
            string compiled = await CompileAsync(templateId, userId);

            string css = string.IsNullOrWhiteSpace(customCss)
                ? Utils.DefaultCSS.Styles
                : customCss;

            return $@"
            <html>
            <head>
            <style>
            {css}
            </style>
            </head>
            <body>
            {compiled}
            </body>
            </html>";
        }


        private static void ValidateScribanTemplate(string value)
        {
            var parsed = Scriban.Template.Parse(value);

            if (parsed.HasErrors)
            {
                var msg = string.Join("; ", parsed.Messages.Select(m => m.Message));
                throw new ArgumentException($"Invalid Scriban template: {msg}");
            }
        }
    }
}
