using Infrastructure.Shared.Dto.Person;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared;

public class FileArchiveModel
{
    public long Id { get; set; }

    public string FileName { get; set; } = null!;

    public string FileType { get; set; } = null!;

    public string FileContent { get; set; } = null!;

    public DateTimeOffset CreatedDate { get; set; }

    public long CreatedUser { get; set; }

    public DateTimeOffset? DeletedDate { get; set; }

    public long? DeletedUser { get; set; }

    public decimal FileSize { get; set; }
    public string FileExtension { get; set; } = null;
    [Newtonsoft.Json.JsonIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    public byte[] FileByteContent => Convert.FromBase64String(FileContent??"");
    public string? FileUrl { get; set; }
    public long? FileEntityTypeId { get; set; }
    public long? EntityId { get; set; }
}
public class FileEntityTypeEntityId {
    public long Id { get; set; }
    public long? FileEntityTypeId { get; set; }
    public long? EntityId { get; set; }
}
