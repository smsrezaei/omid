using Infrastructure.Shared.Dto.ProblemReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Service;

public interface IProblemReportService
{
    public Task<Tuple<List<ProblemReportResponseDto>, long>> Get(int pageNo, int pageCount);
    public Task<ProblemReportResponseDto> GetById(long id);
    public Task<ProblemReportResponseDto> Create(ProblemReportRequestDto model);
    public Task<ProblemReportResponseDto> Update(ProblemReportRequestDto model);
    public Task Patch(string propertyName, object value, long id);
    public Task<ProblemReportResponseDto> Delete(ProblemReportRequestDto model);
}
