using AutoMapper;
using DocumentCore.Dto;
using DocumentCore.Exceptions;
using DocumentFlowSdk.Interfaces;
using Microsoft.Extensions.Logging;

namespace DocumentCore.Services;

public class DocumentService : IDocumentService
{
    private readonly IDocumentSdk _documentSdk;
    private readonly ILogger<DocumentService> _logger;
    private readonly IMapper _mapper;
    public DocumentService(IDocumentSdk documentSdk, ILogger<DocumentService> logger, IMapper mapper)
    {
        _documentSdk = documentSdk;
        _logger = logger;
        _mapper = mapper;
    }

    public DocumentDetailDto GetDocumentById(Guid id)
    {
        try
        {
            var document = _documentSdk.GetDocumentById(id);

            return _mapper.Map<DocumentDetailDto>(document);
        }
        catch (DocumentNotFoundException ex)
        {
            _logger.LogWarning(ex, "Не найден документ с id: {id}", id);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка получения документа с id: {id}", id);
            throw new DocumentServiceException("Ошибка получения документа по id", ex);
        }
    }

    public IEnumerable<DocumentDto> GetDocumentsByUser(string username)
    {
        try
        {
            var documents = _documentSdk.GetDocumentsByUser(username);
            return _mapper.Map<IEnumerable<DocumentDto>>(documents);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Ошибку получения документа для пользователя : {username}", username);
            throw new DocumentServiceException("Ошибка получения документа по имени пользователя", ex);
        }
    }
}
