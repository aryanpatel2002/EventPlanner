using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using EventPlanner.Api.Repositories;
using EventPlanner.Api.Entities;
using EventPlanner.Api.DTOs.Requests;
using EventPlanner.Api.DTOs.Responses;

namespace EventPlanner.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttachmentsController : ControllerBase
    {
        private readonly IAttachmentRepository _attachmentRepository;
        private readonly IMapper _mapper;

        public AttachmentsController(IAttachmentRepository attachmentRepository, IMapper mapper)
        {
            _attachmentRepository = attachmentRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttachmentResponse>>> GetAttachments()
        {
            var attachments = await _attachmentRepository.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<AttachmentResponse>>(attachments));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AttachmentResponse>> GetAttachment(int id)
        {
            var attachment = await _attachmentRepository.GetByIdAsync(id);
            if (attachment == null)
                return NotFound();

            return Ok(_mapper.Map<AttachmentResponse>(attachment));
        }

        [HttpPost]
        public async Task<ActionResult<AttachmentResponse>> CreateAttachment(CreateAttachmentRequest request)
        {
            var attachment = new Attachment
            {
                EventId = request.EventId,
                FileName = request.FileName,
                ContentType = request.ContentType,
                Size = request.Size,
                Url = request.Url
            };

            var createdAttachment = await _attachmentRepository.AddAsync(attachment);
            var response = _mapper.Map<AttachmentResponse>(createdAttachment);

            return CreatedAtAction(nameof(GetAttachment), new { id = createdAttachment.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AttachmentResponse>> UpdateAttachment(int id, UpdateAttachmentRequest request)
        {
            var attachment = await _attachmentRepository.GetByIdAsync(id);
            if (attachment == null)
                return NotFound();

            if (!string.IsNullOrEmpty(request.FileName))
                attachment.FileName = request.FileName;
            if (!string.IsNullOrEmpty(request.ContentType))
                attachment.ContentType = request.ContentType;
            if (request.Size.HasValue)
                attachment.Size = request.Size.Value;
            if (!string.IsNullOrEmpty(request.Url))
                attachment.Url = request.Url;

            var updatedAttachment = await _attachmentRepository.UpdateAsync(attachment);
            return Ok(_mapper.Map<AttachmentResponse>(updatedAttachment));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttachment(int id)
        {
            var attachment = await _attachmentRepository.GetByIdAsync(id);
            if (attachment == null)
                return NotFound();

            await _attachmentRepository.DeleteAsync(attachment);
            return NoContent();
        }
    }
}