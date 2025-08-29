using AutoMapper;
using DocumentCore.Dto;

using DocumentFlowSdk.Models;

namespace DocumentCore.AutoMapperProfiles;

public class DocumentProfile : Profile
{
    public DocumentProfile() 
    {
        CreateMap<Document, DocumentDto>()
            .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id))
            .ForMember(d => d.ContentPreview, opt => opt.MapFrom(s => s.Content))
            .ForMember(d => d.Owner, opt => opt.MapFrom(s => s.Username))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => DetermineStatus(s)));

        CreateMap<Document, DocumentDetailDto>()
            .IncludeBase<Document, DocumentDto>()
            .ForMember(d => d.Version, opt => opt.MapFrom(s => CalculateVersion(s)));

    }
    private string DetermineStatus(Document document)
    {
        var daysSinceModified = (DateTime.Now - document.ModifiedDate).TotalDays;
        return daysSinceModified < 1 ? "New" : "Viewed";
    }

    private int CalculateVersion(Document document)
    {
        return (int)(DateTime.Now - document.CreatedDate).TotalDays / 7 + 1;
    }
}
