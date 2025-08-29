using DocumentFlowSdk.Interfaces;
using DocumentFlowSdk.Models;

namespace DocumentFlowSdk.Implementations;

public class DocumentSdk : IDocumentSdk
{
    public Document? GetDocumentById(Guid id)
    {
        var document = _documents.FirstOrDefault(d => d.Id == id);

        return document;
    }

    public IEnumerable<Document> GetDocumentsByUser(string username)
    {
        if (string.IsNullOrEmpty(username))
            throw new ArgumentNullException("username не может быть null или пустым");

        return _documents.Where(d => d.Username.Equals(username, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    private readonly List<Document> _documents = new()
        {
            new Document
            {
                Id = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
                Title = "Договор аренды",
                Content = "Тело договора аренды",
                Username = "ivanov",
                CreatedDate = DateTime.Now.AddDays(-10),
                ModifiedDate = DateTime.Now.AddDays(-2)
            },
            new Document
            {
                Id = Guid.Parse("4fa85f64-5717-4562-b3fc-2c963f66afa7"),
                Title = "Отчет по арендам",
                Content = "Тело отчета",
                Username = "ivanov",
                CreatedDate = DateTime.Now.AddDays(-5),
                ModifiedDate = DateTime.Now.AddDays(-1)
            },
            new Document
            {
                Id = Guid.Parse("5fa85f64-5717-4562-b3fc-2c963f66afa8"),
                Title = "Договор купли-продажи",
                Content = "Тело договора",
                Username = "petrov",
                CreatedDate = DateTime.Now.AddDays(-15),
                ModifiedDate = DateTime.Now.AddDays(-3)
            }
        };
}
