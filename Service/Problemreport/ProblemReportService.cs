using AutoMapper;
using Infrastructure.Common.Utility;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto.ProblemReport;
using Microsoft.EntityFrameworkCore;
using Repository;
using Repository.ECommerce.UnitOfWork;

namespace Service.ProblemReport
{
    public class ProblemReportService : IProblemReportService
    {
        private readonly IECommerceUnitOfWork _BiUnitOfWork;
        private readonly IMapper _mapper;

        public ProblemReportService(IECommerceUnitOfWork BiUnitOfWork, IMapper mapper)
        {
            _BiUnitOfWork = BiUnitOfWork;
            _mapper = mapper;
        }

        public async Task<Tuple<List<ProblemReportResponseDto>, long>> Get(int pageNo, int pageCount)
        {
            return new Tuple<List<ProblemReportResponseDto>, long>
                (
                _mapper.Map<List<ProblemReportResponseDto>>(
                _BiUnitOfWork.ProblemReportRepository.FindAll().Skip((pageNo) * pageCount).Take(pageCount).ToList())
                ,
                _BiUnitOfWork.ProblemReportRepository.FindAll().Count()
                );
        }

        public async Task<ProblemReportResponseDto> GetById(long id)
        {
            return _mapper.Map<ProblemReportResponseDto>(
                await _BiUnitOfWork.ProblemReportRepository.Find(id));
        }
        public async Task<ProblemReportResponseDto> Create(ProblemReportRequestDto model)
        {
            var entity = _mapper.Map<Entities.Models.ECommerce.ProblemReport>(model);
            _BiUnitOfWork.ProblemReportRepository.Create(entity);
            await _BiUnitOfWork.Save();
            return _mapper.Map<ProblemReportResponseDto>(entity);
        }
        public async Task<ProblemReportResponseDto> Update(ProblemReportRequestDto model)
        {
            var entity = _mapper.Map<Entities.Models.ECommerce.ProblemReport>(model);
            _BiUnitOfWork.ProblemReportRepository.Update(entity);
            await _BiUnitOfWork.Save();
            return _mapper.Map<ProblemReportResponseDto>(entity);
        }
        public async Task Patch(string propertyName, object value, long id)
        {
            var entry = (_BiUnitOfWork.GetDbContext() as ECommerceContext).ProblemReports.FirstOrDefault(x => x.Id == id);
            Type t = _BiUnitOfWork.GetDbContext().Entry(entry).Property(propertyName).Metadata.ClrType;
            var newValue = ChangeTypeUtility.ChangeType(value, t);
            _BiUnitOfWork.GetDbContext().Entry(entry).Property(propertyName).CurrentValue = newValue;
            _BiUnitOfWork.GetDbContext().Entry(entry).State = EntityState.Modified;
            await _BiUnitOfWork.Save();
        }
        public async Task<ProblemReportResponseDto> Delete(ProblemReportRequestDto model)
        {
            var entity = _mapper.Map<Entities.Models.ECommerce.ProblemReport>(model);
            _BiUnitOfWork.ProblemReportRepository.Delete(entity);
            await _BiUnitOfWork.Save();
            return _mapper.Map<ProblemReportResponseDto>(entity);
        }
    }
}
