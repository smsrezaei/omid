using AutoMapper;
using Entities.Models.ECommerce;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto.Common;
using Repository.ECommerce.UnitOfWork;

namespace Service.Common
{
    public class CommonService : ICommonService
    {
        private readonly IECommerceUnitOfWork _BiUnitOfWork;
        private readonly IMapper _mapper;

        public CommonService(IECommerceUnitOfWork BiUnitOfWork, IMapper mapper)
        {
            _BiUnitOfWork = BiUnitOfWork;
            _mapper = mapper;
        }


        public async Task<Tuple<List<CityDto>, long>> GetCity(int stateId)
        {
            return new Tuple<List<CityDto>, long>(
                _mapper.Map<List<CityDto>>(
                _BiUnitOfWork.CityRepository.FindByCondition(x => x.StateId == stateId).ToList())
                ,
                _BiUnitOfWork.CityRepository.FindByCondition(x => x.StateId == stateId).Count());
        }
        public async Task<CityDto> GetCityByCityId(int cityId) { return _mapper.Map<CityDto>(_BiUnitOfWork.CityRepository.FindByCondition(x => x.Id == cityId).FirstOrDefault()); }
        public async Task<Tuple<List<CommentTypeDto>, long>> GetCommentType()
        {
            return new Tuple<List<CommentTypeDto>, long>
                (
                _mapper.Map<List<CommentTypeDto>>(
                _BiUnitOfWork.CommentTypeRepository.FindAll().ToList())
                ,
                _BiUnitOfWork.CommentTypeRepository.FindAll().Count());
        }
        public async Task<Tuple<List<MessageTypeDto>, long>> GetMessageType()
        {
            return new Tuple<List<MessageTypeDto>, long>(
                _mapper.Map<List<MessageTypeDto>>(
                    _BiUnitOfWork.MessageTypeRepository.FindAll().ToList()),
                    _BiUnitOfWork.MessageTypeRepository.FindAll().Count());
        }
        public async Task<Tuple<List<PersonTypeDto>, long>> GetPersonType()
        {
            return new Tuple<List<PersonTypeDto>, long>(
                _mapper.Map<List<PersonTypeDto>>(
                _BiUnitOfWork.PersonTypeRepository.FindAll().ToList()),
                _BiUnitOfWork.PersonTypeRepository.FindAll().Count());
        }
        public async Task<Tuple<List<RoleDto>, long>> GetRole()
        {
            return new Tuple<List<RoleDto>, long>
                (
                _mapper.Map<List<RoleDto>>(
                _BiUnitOfWork.RoleRepository.FindAll().ToList()),
                _BiUnitOfWork.RoleRepository.FindAll().Count());
        }
        public async Task<Tuple<List<StateDto>, long>> GetState()
        {
            return new Tuple<List<StateDto>, long>(
                _mapper.Map<List<StateDto>>(
                    _BiUnitOfWork.StateRepository.FindAll().ToList()),
                    _BiUnitOfWork.StateRepository.FindAll().Count());
        }
        public async Task<Tuple<List<ProblemReportTypeDto>, long>> GetProblemReportType()
        {
            return new Tuple<List<ProblemReportTypeDto>, long>
                (
                _mapper.Map<List<ProblemReportTypeDto>>(
                    _BiUnitOfWork.ProblemReportTypeRepository.FindAll().ToList()),
                    _BiUnitOfWork.ProblemReportTypeRepository.FindAll().Count()
                );
        }
        public async Task<Tuple<List<ReportTypeDto>, long>> GetReportTypeByProblemReportTypeId(long Id)
        {
            return new Tuple<List<ReportTypeDto>, long>
                (
                _mapper.Map<List<ReportTypeDto>>(
                    _BiUnitOfWork.ReportTypeRepository.FindByCondition(i => i.ProblemReportTypeId == Id).ToList()),
                    _BiUnitOfWork.ReportTypeRepository.FindByCondition(i => i.ProblemReportTypeId == Id).Count()
                );
        }
        public async Task<Tuple<List<FileEntityTypeDto>, long>> GetFileEntityType()
        {
            return new Tuple<List<FileEntityTypeDto>, long>
                (
                _mapper.Map<List<FileEntityTypeDto>>(
                    _BiUnitOfWork.FileEntityTypeRepository.FindAll().ToList()),
                    _BiUnitOfWork.FileEntityTypeRepository.FindAll().Count()
                );
        }

    }
}
