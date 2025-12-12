using System.Threading.Tasks;
using EventPlanner.Api.Entities;

namespace EventPlanner.Api.Repositories
{
    public interface IAttachmentRepository
    {
        Task<IEnumerable<Attachment>> GetAllAsync();
        Task<Attachment> GetByIdAsync(int id);
        Task<Attachment> AddAsync(Attachment attachment);
        Task<Attachment> UpdateAsync(Attachment attachment);
        Task DeleteAsync(Attachment attachment);
    }
}
