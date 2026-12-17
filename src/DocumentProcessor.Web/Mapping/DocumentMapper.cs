using DocumentProcessor.Web.Models;
using Riok.Mapperly.Abstractions;

namespace DocumentProcessor.Web.Mapping;

[Mapper]
public partial class DocumentMapper
{
    [MapperIgnoreSource(nameof(Document.FileName))]
    [MapperIgnoreSource(nameof(Document.StoragePath))]
    [MapperIgnoreSource(nameof(Document.UploadedBy))]
    [MapperIgnoreSource(nameof(Document.IsDeleted))]
    public partial DocumentDto ToDto(Document document);

    [MapperIgnoreSource(nameof(Document.FileName))]
    [MapperIgnoreSource(nameof(Document.StoragePath))]
    [MapperIgnoreSource(nameof(Document.UploadedBy))]
    [MapperIgnoreSource(nameof(Document.IsDeleted))]
    public partial IQueryable<DocumentDto> ProjectToDto(IQueryable<Document> query);
}
