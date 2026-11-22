using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Common.ElasticSearch.Model;

[Serializable]
public abstract class DocumentBase
{
    protected DocumentBase()
    {
    }
    protected DocumentBase(long id, DateTimeOffset? modifiedAt, DateTimeOffset createdAt, bool isDeleted, DateTimeOffset? deletedAt)
    {
        Id = id;
        ModifiedAt = modifiedAt;
        CreatedAt = createdAt;
        IsDeleted = isDeleted;
        DeletedAt = deletedAt;
    }
    public long Id { get; set; }
    //public Guid Id { get; set; } = Guid.NewGuid() ;
    public DateTimeOffset? ModifiedAt { get; set; }
    public DateTimeOffset? CreatedAt { get; set; } = DateTime.Now;
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
}