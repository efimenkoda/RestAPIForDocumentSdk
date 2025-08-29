using DocumentCore.Dto;
using DocumentCore.Exceptions;
using DocumentCore.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DocumentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _documentService;
        private readonly ILogger<DocumentsController> _logger;
        public DocumentsController(IDocumentService documentService, ILogger<DocumentsController> logger)
        {
            _documentService = documentService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetDocumentsByUser([FromQuery] string user)
        {
            try
            {
                if (string.IsNullOrEmpty(user))
                {
                    return BadRequest("Необходимо указать параметр пользователя");
                }

                var documents = _documentService.GetDocumentsByUser(user);

                if (!documents.Any())
                {
                    _logger.LogInformation("Ошибка получения документа для пользователя {User}", user);
                    return NotFound($"Документы не найдена для указанного пользователя {user}");
                } 
                return Ok(documents);
            }
            catch (DocumentServiceException ex)
            {
                _logger.LogError(ex, "Ошибка получения документа для пользователя {User}", user);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Непредвиденная ошибка при получении документов для пользователя {User}", user);
                return StatusCode(500, "An unexpected error occurred");
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetDocumentById(Guid id)
        {
            try
            {
                var document = _documentService.GetDocumentById(id);
                return Ok(document);
            }
            catch (DocumentNotFoundException ex)
            {
                _logger.LogWarning(ex, "Документа с id {id} не найден", id);
                return NotFound($"Документ с id {id} не найден");
            }
            catch (DocumentServiceException ex)
            {
                _logger.LogError(ex, "Ошибка получения документа с id {id}", id);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Непредвиденная ошибка при получении документа с id {id}", id);
                return StatusCode(500, "An unexpected error occurred");
            }
        }


    }
}
