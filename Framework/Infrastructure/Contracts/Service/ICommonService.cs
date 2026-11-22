using Infrastructure.Shared.Dto.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Service;

public interface ICommonService
{
    public Task<Tuple<List<CityDto>, long>> GetCity(int stateId);
    public Task<CityDto> GetCityByCityId(int cityId);
    public Task<Tuple<List<CommentTypeDto>, long>> GetCommentType();
    public Task<Tuple<List<MessageTypeDto>, long>> GetMessageType();
    public Task<Tuple<List<PersonTypeDto>, long>> GetPersonType();
    public Task<Tuple<List<RoleDto>, long>> GetRole();
    public Task<Tuple<List<StateDto>, long>> GetState();
    public Task<Tuple<List<ProblemReportTypeDto>, long>> GetProblemReportType();
    public Task<Tuple<List<ReportTypeDto>, long>> GetReportTypeByProblemReportTypeId(long Id);
    public Task<Tuple<List<FileEntityTypeDto>, long>> GetFileEntityType();
}
