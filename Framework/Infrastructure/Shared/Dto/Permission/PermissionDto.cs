using Infrastructure.Common.ElasticSearch.Model;
using Infrastructure.Common.RedisCache.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Permission;

[DataContract]
public class PermissionDto : BaseModel
{
    [DataMember(Order = 2)]
    public long Id { get; set; }
    [DataMember(Order = 3)]
    public string Controller { get; set; } = null!;
    [DataMember(Order = 4)]
    public string Action { get; set; } = null!;
    [DataMember(Order = 5)]
    public string Roles { get; set; } = null!;
}

[DataContract]
public class PermissionDtoDocument : DocumentBase
{
    //[DataMember(Order = 2)]
    //public long Id { get; set; }
    [DataMember(Order = 3)]
    public string Controller { get; set; } = null!;
    [DataMember(Order = 4)]
    public string Action { get; set; } = null!;
    [DataMember(Order = 5)]
    public string Roles { get; set; } = null!;
}