using DocumentCore.Dto;

namespace DocumentCore.Services;

public interface IDocumentService
{
    IEnumerable<DocumentDto> GetDocumentsByUser(string username);
    DocumentDetailDto GetDocumentById(Guid id);
}
