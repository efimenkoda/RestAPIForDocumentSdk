using DocumentFlowSdk.Models;

namespace DocumentFlowSdk.Interfaces;

public interface IDocumentSdk
{
    IEnumerable<Document> GetDocumentsByUser(string username);
    Document? GetDocumentById(Guid id);
}
