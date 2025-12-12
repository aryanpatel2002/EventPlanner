using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EventPlanner.Api.Data;
using EventPlanner.Api.Entities;

namespace EventPlanner.Api.Repositories.Impl
{
    public class AttachmentRepository : IAttachmentRepository
    {
        private readonly AppDbContext _db;
        public AttachmentRepository(AppDbContext db) => _db = db;

        public async Task<IEnumerable<Attachment>> GetAllAsync()
        {
            return await _db.Attachments.ToListAsync();
        }

        public async Task<Attachment> GetByIdAsync(int id)
        {
            return await _db.Attachments.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Attachment> AddAsync(Attachment attachment)
        {
            _db.Attachments.Add(attachment);
            await _db.SaveChangesAsync();
            return attachment;
        }

        public async Task<Attachment> UpdateAsync(Attachment attachment)
        {
            _db.Attachments.Update(attachment);
            await _db.SaveChangesAsync();
            return attachment;
        }

        public async Task DeleteAsync(Attachment attachment)
        {
            _db.Attachments.Remove(attachment);
            await _db.SaveChangesAsync();
        }
    }
}
