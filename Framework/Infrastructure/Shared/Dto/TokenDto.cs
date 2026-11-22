using Infrastructure.Common.RedisCache.Model;
using StackExchange.Redis;
using System.Runtime.Serialization;

namespace Infrastructure.Shared.Dto;

public class TokenDto : BaseModel
{
    private string _refreshToken;
    [DataMember]
    public string AccessToken  { get; set; }
    [DataMember]
    public string RefreshToken { get { return _refreshToken; } set { _refreshToken = value; this.Id = value; }  }
    [DataMember]
    public string UserName { get; set; }
    [DataMember]
    public string Guid { get; set; }
    [DataMember]
    public long UserId { get; set; }
    [DataMember]
    public string Roles { get; set; }
    //[DataMember(Order = 2)]
    //public string RolesHash => Infrastructure.Common.Utility.MD5Utility.CreateMD5(Roles);
    [DataMember]
    public string EwanoId { get; set; }
}
    //[DataMember]
    //public string EwanoToken { get; set; }
    //[DataMember]
    //public string EwanoRefreshToken { get; set; }