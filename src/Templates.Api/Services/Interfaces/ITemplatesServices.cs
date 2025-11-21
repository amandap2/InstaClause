using Templates.Api.Entities;

namespace Templates.Api.Services.Interfaces
{
    public interface ITemplatesServices
    {
        Task<IEnumerable<Template>> GetAllAsync();
        Task<Template?> GetByIdAsync(int id);
        Task<Template> CreateAsync(Template template);
        Task<bool> UpdateAsync(int id, Template template);
        Task<bool> DeleteAsync(int id);
        Task<string> CompileAsync(int templateId, int userId);
        Task<string> CompileHtmlAsync(int templateId, int userId, string? customCss);
    }
}
