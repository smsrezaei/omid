using AutoMapper;
using CsvHelper;
using CsvHelper.Configuration;
using Infrastructure.Common.Utility;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto;
using Infrastructure.Shared.Dto.Common;
using Infrastructure.Shared.Dto.UserRole;
using Microsoft.EntityFrameworkCore;
using Repository.ECommerce.UnitOfWork;
using Repository.User.UnitOfWork;
using System.Data;
using System.Globalization;
using Infrastructure.Shared.Dto.ECommerce; 

namespace Service.ECommerce;

public class ECommerceiUserService : IECommerceService
{
    private readonly IECommerceUnitOfWork _ECommerceUnitOfWork;
    private readonly IUserUnitOfWork _userUnitOfWork;
    private readonly IMapper _mapper;

    public ECommerceiUserService(IECommerceUnitOfWork BiUnitOfWork, IUserUnitOfWork userUnitOfWork, IMapper mapper)
    {
        _ECommerceUnitOfWork = BiUnitOfWork;
        _mapper = mapper;
        _userUnitOfWork = userUnitOfWork;
    }

    public async Task<List<ECommerceUserDto>> Get()
    {
        return _mapper.Map<List<ECommerceUserDto>>(
            _ECommerceUnitOfWork.UserRepository.FindAll().ToList());
    }
    public async Task<ECommerceUserDto> GetById(long id)
    {
        return _mapper.Map<ECommerceUserDto>(
            await _ECommerceUnitOfWork.UserRepository.Find(id));
    }
    public async Task<ECommerceUserDto> GetUserProfileById(long id)
    {
        var response = await _ECommerceUnitOfWork.UserRepository.FindByCondition(x => x.Id == id)
            .Include(y => y.Person)
            .Include(x => x.UserRoles)
            .FirstOrDefaultAsync();
        var result = _mapper.Map<ECommerceUserDto>(
            response
            );
        return result;
    }
    public async Task<ECommerceUserDto> GetByGuid(string guid)
    {
        var response = await _ECommerceUnitOfWork.UserRepository.FindByCondition(x => x.TinaUserId == guid /*&& x.IsActive == true*/)
            .Include(y => y.Person)
            .Include(x => x.UserRoles)
            .FirstOrDefaultAsync();

        return _mapper.Map<ECommerceUserDto>(response);
    }
    public async Task<List<RoleDto>> GetUserRoles(ECommerceUserDto user)
    {
        return _mapper.Map<List<RoleDto>>(
            _ECommerceUnitOfWork.UserRoleRepository.FindByCondition(x => x.UserId == user.Id)
                .Include(x => x.Role).Select(x => x.Role).ToList());
    }
    public async Task<ECommerceUserDto> Create(ECommerceUserDto model)
    {
        var entity = _mapper.Map<Entities.Models.ECommerce.User>(model);
        _ECommerceUnitOfWork.UserRepository.Create(entity);
        await _ECommerceUnitOfWork.Save();
        return _mapper.Map<ECommerceUserDto>(entity);
    }
    public async Task AssignRoleToUser(ECommerceUserDto user, List<RoleDto> roleList)
    {
        List<UserRoleDto> userRoles = new List<UserRoleDto>();
        foreach (RoleDto role in roleList)
        {
            userRoles.Add(new UserRoleDto { UserId = user.Id, RoleId = role.Id });
        }
        _ECommerceUnitOfWork.UserRoleRepository.CreateRange(_mapper.Map<List<Entities.Models.ECommerce.UserRole>>(userRoles));
        await _ECommerceUnitOfWork.Save();
    }
    public async Task<Tuple<List<ECommerceUserDto>, long>> UserFilter(ECommerceUserFilterDto model, int pageNo, int pageCount)
    {
        IQueryable<Entities.Models.ECommerce.User> result = _ECommerceUnitOfWork.UserRepository.FindAll().Include(y => y.Person).Include(x => x.UserRoles);
        if (model.PhoneNumber != null || model.Name != null || model.Family != null)
        {
            result = result.Where(x =>
            (model.PhoneNumber != null && x.Person.PhoneNumber.Contains(model.PhoneNumber)) ||
            (model.Name != null && x.Person.Name.Contains(model.Name)) ||
            (model.Family != null && x.Person.Family.Contains(model.Family))
            );
        }
        return new Tuple<List<ECommerceUserDto>, long>
            (
            _mapper.Map<List<ECommerceUserDto>>(result.Skip((pageNo) * pageCount).Take(pageCount).ToList())
            ,
            result.Count());
    }
    public async Task<Tuple<List<ECommerceUserDto>, long>> ECommerceSearch(ECommerceUserFilterRequestDto model, int pageNo, int pageCount)
    {
        var query = _ECommerceUnitOfWork.UserRepository.FindAll()
            .Include(x => x.Person)
            .Include(x => x.UserRoles).DefaultIfEmpty();
        
        //User
        if (model.Id > 0)
        {
            query = query.Where(x => x.Id == model.Id);
        }
        if (model.TinaUserId != null)
        {
            query = query.Where(x => x.TinaUserId == model.TinaUserId);
        }
        if (model.IsActive != null)
        {
            query = query.Where(x => x.IsActive == model.IsActive);
        }
        
        //Person
        if (model.PersonId != null)
        {
            query = query.Where(x => x.Person.Id == model.PersonId);
        }
        if (model.PersonName != null)
        {
            query = query.Where(x => x.Person.Name.Contains(model.PersonName));
        }
        if (model.PersonFamily != null)
        {
            query = query.Where(x => x.Person.Family.Contains(model.PersonFamily));
        }
        if (model.PersonNationalCode != null)
        {
            query = query.Where(x => x.Person.NationalCode == model.PersonNationalCode);
        }
        if (model.PersonEmail != null)
        {
            query = query.Where(x => x.Person.Email == model.PersonEmail);
        }
        if (model.PersonRoles != null)
        {
            foreach(var role in model.PersonRoles)
            {
                query = query.Where(x => x.UserRoles.Any(y => y.RoleId == role.RoleId));
            }
        }

        if (model.PersonShortDescription != null)
        {
            query = query.Where(x => x.Person.ShortDescription.Contains(model.PersonShortDescription));
        }
        if (model.PersonDescription != null)
        {
            query = query.Where(x => x.Person.Description.Contains(model.PersonDescription));
        }
        if (model.PersonPicture > 0)
        {
            query = query.Where(x => x.Person.Picture == model.PersonPicture);
        }
        if (model.PersonAddress != null)
        {
            query = query.Where(x => x.Person.Address.Contains(model.PersonAddress));
        }
        if (model.PersonWebSite != null)
        {
            query = query.Where(x => x.Person.WebSite.Contains(model.PersonWebSite));
        }
        if (model.PersonGender != null)
        {
            query = query.Where(x => x.Person.Gender == model.PersonGender);
        }
        if (model.PersonPhoneNumber != null)
        {
            query = query.Where(x => x.Person.PhoneNumber == model.PersonPhoneNumber);
        }
        if (model.PersonEducationLevelId != null)
        {
            query = query.Where(x => x.Person.EducationLevelId == model.PersonEducationLevelId);
        }
        if (model.PersonMajorFieldId != null)
        {
            query = query.Where(x => x.Person.MajorFieldId == model.PersonMajorFieldId);
        }
        if (model.PersonUniversityId != null)
        {
            query = query.Where(x => x.Person.UniversityId == model.PersonUniversityId);
        }
        if (model.PersonUpdatedUser != null)
        {
            query = query.Where(x => x.Person.UpdatedUser == model.PersonUpdatedUser);
        }
        if (model.PersonDeletedUser != null)
        {
            query = query.Where(x => x.Person.DeletedUser == model.PersonDeletedUser);
        }
        if (model.PersonIsActive != null)
        {
            query = query.Where(x => x.Person.IsActive == model.PersonIsActive);
        }
        if (model.PersonCityId != null)
        {
            query = query.Where(x => x.Person.CityId == model.PersonCityId);
        }
        if (model.PersonEnName != null)
        {
            query = query.Where(x => x.Person.EnName.Contains(model.PersonEnName));
        }
        if (model.PersonEnFamily != null)
        {
            query = query.Where(x => x.Person.EnFamily.Contains(model.PersonEnFamily));
        }
        if (model.PersonCompanyName != null)
        {
            query = query.Where(x => x.Person.CompanyName.Contains(model.PersonCompanyName));
        }
        if (model.PersonJobTitle != null)
        {
            query = query.Where(x => x.Person.JobTitle.Contains(model.PersonJobTitle));
        }
        if (model.PersonJobPostTypeId != null)
        {
            query = query.Where(x => x.Person.JobPostTypeId == model.PersonJobPostTypeId);
        }
        if (model.PersonMajorFieldOrientation != null)
        {
            query = query.Where(x => x.Person.MajorFieldOrientation == model.PersonMajorFieldOrientation);
        }
        if (model.PersonIsJobSeeker != null)
        {
            query = query.Where(x => x.Person.IsJobSeeker == model.PersonIsJobSeeker);
        }
        if (model.PersonFundametalId != null)
        {
            query = query.Where(x => x.Person.FundametalId == model.PersonFundametalId);
        }
        if (model.PersonGradeId != null)
        {
            query = query.Where(x => x.Person.GradeId == model.PersonGradeId);
        }
        if (model.PersonFieldId != null)
        {
            query = query.Where(x => x.Person.FieldId == model.PersonFieldId);
        }
        
        if (model.PersonCreatedDate != null) {
            query = query.Where(x => x.Person.CreatedDate.Date == model.PersonCreatedDate.Value.Date);
        }
        if (model.PersonCreatedDateFrom != null)
        {
            query = query.Where(x => x.Person.CreatedDate.Date >= model.PersonCreatedDateFrom.Value.Date);
        }
        if (model.PersonCreatedDateTo != null)
        {
            query = query.Where(x => x.Person.CreatedDate.Date <= model.PersonCreatedDateTo.Value.Date);
        }

        if (model.PersonBirthDate != null)
        {
            query = query.Where(x => x.Person.BirthDate.HasValue &&
                                      x.Person.BirthDate.Value.Date == model.PersonBirthDate.Value.Date);
        }
        if (model.PersonDeletedDate != null)
        {
            query = query.Where(x => x.Person.DeletedDate.HasValue &&
                                      x.Person.DeletedDate.Value.Date == model.PersonDeletedDate.Value.Date);
        }
        if (model.PersonUpdatedDate != null)
        {
            query = query.Where(x => x.Person.UpdatedDate.HasValue &&
                                      x.Person.UpdatedDate.Value.Date == model.PersonUpdatedDate.Value.Date);
        }
        if (model.PersonPersonTypeId != null)
        {
            query = query.Where(x => x.Person.PersonTypeId == model.PersonPersonTypeId);
        }
        if (model.PersonCreatedUser != 0)
        {
            query = query.Where(x => x.Person.CreatedUser == model.PersonCreatedUser);
        }
        if (model.PersonIsComplete != null)
        {
            query = query.Where(x => x.Person.IsComplete == model.PersonIsComplete);
        }
        if (model.PersonResumeUrl != null)
        {
            query = query.Where(x => x.Person.ResumeUrl == model.PersonResumeUrl);
        }
        if (model.PersonPictureUrl != null)
        {
            query = query.Where(x => x.Person.PictureUrl == model.PersonPictureUrl);
        }


        if (model.SortOrder != null) {
            var ascDesc = "ASC";
            if (model.SortOrder.Contains("DESC")) ascDesc = "DESC";
            model.SortOrder = model.SortOrder.Replace("ASC", "").Replace("DESC", "").Replace(" ", "");

            if (model.SortOrder == "Id" && ascDesc == "ASC") query = query.OrderBy(x => x.Id);
            if (model.SortOrder == "Id" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Id);

            if (model.SortOrder == "TinaUserId" && ascDesc == "ASC") query = query.OrderBy(x => x.TinaUserId);
            if (model.SortOrder == "TinaUserId" && ascDesc == "DESC") query = query.OrderByDescending(x => x.TinaUserId);

            if (model.SortOrder == "IsActive" && ascDesc == "ASC") query = query.OrderBy(x => x.IsActive);
            if (model.SortOrder == "IsActive" && ascDesc == "DESC") query = query.OrderByDescending(x => x.IsActive);

            if (model.SortOrder == "PersonId" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.Id);
            if (model.SortOrder == "PersonId" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.Id);

            if (model.SortOrder == "PersonName" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.Name);
            if (model.SortOrder == "PersonName" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.Name);

            if (model.SortOrder == "PersonFamily" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.Family);
            if (model.SortOrder == "PersonFamily" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.Family);

            if (model.SortOrder == "PersonNationalCode" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.NationalCode);
            if (model.SortOrder == "PersonNationalCode" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.NationalCode);

            if (model.SortOrder == "PersonEmail" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.Email);
            if (model.SortOrder == "PersonEmail" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.Email);

            if (model.SortOrder == "PersonPersonTypeId" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.PersonTypeId);
            if (model.SortOrder == "PersonPersonTypeId" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.PersonTypeId);

            if (model.SortOrder == "PersonUserId" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.UserId);
            if (model.SortOrder == "PersonUserId" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.UserId);

            if (model.SortOrder == "PersonShortDescription" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.ShortDescription);
            if (model.SortOrder == "PersonShortDescription" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.ShortDescription);

            if (model.SortOrder == "PersonDescription" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.Description);
            if (model.SortOrder == "PersonDescription" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.Description);

            if (model.SortOrder == "PersonPicture" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.Picture);
            if (model.SortOrder == "PersonPicture" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.Picture);

            if (model.SortOrder == "PersonAddress" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.Address);
            if (model.SortOrder == "PersonAddress" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.Address);

            if (model.SortOrder == "PersonWebSite" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.WebSite);
            if (model.SortOrder == "PersonWebSite" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.WebSite);

            if (model.SortOrder == "PersonGender" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.Gender);
            if (model.SortOrder == "PersonGender" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.Gender);

            if (model.SortOrder == "PersonPhoneNumber" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.PhoneNumber);
            if (model.SortOrder == "PersonPhoneNumber" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.PhoneNumber);

            if (model.SortOrder == "PersonCreatedDate" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.CreatedDate);
            if (model.SortOrder == "PersonCreatedDate" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.CreatedDate);

            if (model.SortOrder == "PersonCreatedUser" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.CreatedUser);
            if (model.SortOrder == "PersonCreatedUser" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.CreatedUser);

            if (model.SortOrder == "PersonBirthDate" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.BirthDate);
            if (model.SortOrder == "PersonBirthDate" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.BirthDate);

            if (model.SortOrder == "PersonMajorFieldId" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.MajorFieldId);
            if (model.SortOrder == "PersonMajorFieldId" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.MajorFieldId);

            if (model.SortOrder == "PersonUniversityId" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.UniversityId);
            if (model.SortOrder == "PersonUniversityId" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.UniversityId);

            if (model.SortOrder == "PersonUpdatedDate" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.UpdatedDate);
            if (model.SortOrder == "PersonUpdatedDate" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.UpdatedDate);

            if (model.SortOrder == "PersonUpdatedUser" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.UpdatedUser);
            if (model.SortOrder == "PersonUpdatedUser" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.UpdatedUser);

            if (model.SortOrder == "PersonDeletedDate" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.DeletedDate);
            if (model.SortOrder == "PersonDeletedDate" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.DeletedDate);

            if (model.SortOrder == "PersonDeletedUser" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.DeletedUser);
            if (model.SortOrder == "PersonDeletedUser" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.DeletedUser);

            if (model.SortOrder == "PersonIsActive" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.IsActive);
            if (model.SortOrder == "PersonIsActive" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.IsActive);

            if (model.SortOrder == "PersonCityId" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.CityId);
            if (model.SortOrder == "PersonCityId" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.CityId);

            if (model.SortOrder == "PersonPictureUrl" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.PictureUrl);
            if (model.SortOrder == "PersonPictureUrl" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.PictureUrl);

            if (model.SortOrder == "PersonEnName" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.EnName);
            if (model.SortOrder == "PersonEnName" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.EnName);

            if (model.SortOrder == "PersonEnFamily" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.EnFamily);
            if (model.SortOrder == "PersonEnFamily" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.EnFamily);

            if (model.SortOrder == "PersonCompanyName" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.CompanyName);
            if (model.SortOrder == "PersonCompanyName" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.CompanyName);

            if (model.SortOrder == "PersonJobTitle" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.JobTitle);
            if (model.SortOrder == "PersonJobTitle" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.JobTitle);

            if (model.SortOrder == "PersonJobPostTypeId" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.JobPostTypeId);
            if (model.SortOrder == "PersonJobPostTypeId" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.JobPostTypeId);

            if (model.SortOrder == "PersonMajorFieldOrientation" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.MajorFieldOrientation);
            if (model.SortOrder == "PersonMajorFieldOrientation" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.MajorFieldOrientation);

            if (model.SortOrder == "PersonResumeUrl" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.ResumeUrl);
            if (model.SortOrder == "PersonResumeUrl" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.ResumeUrl);

            if (model.SortOrder == "PersonIsComplete" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.IsComplete);
            if (model.SortOrder == "PersonIsComplete" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.IsComplete);

            if (model.SortOrder == "PersonIsJobSeeker" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.IsJobSeeker);
            if (model.SortOrder == "PersonIsJobSeeker" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.IsJobSeeker);

            if (model.SortOrder == "PersonFundametalId" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.FundametalId);
            if (model.SortOrder == "PersonFundametalId" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.FundametalId);

            if (model.SortOrder == "PersonGradeId" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.GradeId);
            if (model.SortOrder == "PersonGradeId" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.GradeId);

            if (model.SortOrder == "PersonFieldId" && ascDesc == "ASC") query = query.OrderBy(x => x.Person.FieldId);
            if (model.SortOrder == "PersonFieldId" && ascDesc == "DESC") query = query.OrderByDescending(x => x.Person.FieldId);
            //
            //...
            //

        }

        var count = query.Count();
        var data = await query.Skip((pageNo) * pageCount).Take(pageCount).ToListAsync();
        var data2 = _mapper.Map<List<ECommerceUserDto>>(data);

        var response = new Tuple<List<ECommerceUserDto>, long>(data2, count);
        return response;
    }
    public async Task<string> ECommerceSearchCSV(ECommerceUserFilterRequestDto model, int pageNo, int pageCount)
    {
        var ECommerce = await this.ECommerceSearch(model, pageNo, pageCount);
        var records = ECommerce.Item1;
        using (var writer = new StringWriter())
        using (var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)))
        {
            csv.WriteRecords(records);
            return writer.ToString();
        }
    }

    public async Task<ECommerceUserDto> CreateUserProfile(ECommerceUserDto model)
    {
        if (model.Person == null) { throw new Exception("Validation Error : Person object can not be null"); }
        using (var transaction = _ECommerceUnitOfWork.GetDbContext().Database.BeginTransaction())
        {
            try
            {
                //step 1 Tina user 
                model.TinaUserId = Guid.NewGuid().ToString();
                if (string.IsNullOrEmpty(model.Password)) model.Password = RandomCode.GenerateRandomCode(8);
                var TinaUser = new UserRegistrationDto()
                {
                    Id = model.TinaUserId,
                    Email = model.Person.Email,
                    FirstName = model.Person.Name,
                    LastName = model.Person.Family,
                    Gender = model.Person.Gender,
                    Password = model.Password,
                    PhoneNumber = model.Person.PhoneNumber,
                    UserName = model.Person.PhoneNumber,
                };
                var userRegistration = _mapper.Map<Entities.Models.User>(TinaUser);
                _userUnitOfWork.UserRepository.Create(userRegistration);
                await _userUnitOfWork.Save();
                //step 1
                //step 2 Bi user 
                var elearnUser = new ECommerceUserDto
                {
                    TinaUserId = model.TinaUserId,
                    IsActive = true,
                };
                var ECommerceEntity = _mapper.Map<Entities.Models.ECommerce.User>(elearnUser);
                _ECommerceUnitOfWork.UserRepository.Create(ECommerceEntity);
                await _ECommerceUnitOfWork.Save();
                model.Id = ECommerceEntity.Id;
                //step 2 
                //step 3 person
                model.Person.UserId = ECommerceEntity.Id;
                var personEntity = _mapper.Map<Entities.Models.ECommerce.Person>(model.Person);
                _ECommerceUnitOfWork.PersonRepository.Create(personEntity);
                await _ECommerceUnitOfWork.Save();
                model.Person.Id = personEntity.Id;
                //step 3 
                //step 4 role
                if (model.UserRoles != null)
                {
                    if (!model.UserRoles.Where(x => x.RoleId == 1).Any())
                    {
                        model.UserRoles.Add(new UserRoleDto { RoleId = 1 });
                    }
                    foreach (var item in model.UserRoles)
                    {
                        item.UserId = ECommerceEntity.Id;
                    }
                    var rolesEntity = _mapper.Map<List<Entities.Models.ECommerce.UserRole>>(model.UserRoles);
                    _ECommerceUnitOfWork.UserRoleRepository.CreateRange(rolesEntity);
                    await _ECommerceUnitOfWork.Save();
                    model.UserRoles = _mapper.Map<List<UserRoleDto>>(rolesEntity);
                }
                //step 4 
                await transaction.CommitAsync();
                var result = _mapper.Map<ECommerceUserDto>(model);
                result.Password = "";
                return result;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw ex;
            }
        }
    }
    public async Task<ECommerceUserDto> UpdateUserProfile(ECommerceUserDto model)
    {
        using (var transaction = _ECommerceUnitOfWork.GetDbContext().Database.BeginTransaction())
        {
            try
            {
                if (model.TinaUserId != null)
                {
                    var TinaUser = await _userUnitOfWork.UserRepository.Find(model.TinaUserId);

                    TinaUser.Email = model.Person.Email;
                    TinaUser.FirstName = model.Person.Name;
                    TinaUser.LastName = model.Person.Family;
                    if (!string.IsNullOrEmpty(model.Password))
                    {
                        TinaUser.PasswordHash = Rijndael.Encrypt(model.Password);
                    }
                    //var userRegistration = _mapper.Map<Entities.Models.User>(TinaUser);
                    _userUnitOfWork.UserRepository.Update(TinaUser);
                    await _userUnitOfWork.Save();
                }

                var ECommerce = await _ECommerceUnitOfWork.UserRepository.Find(model.Id);
                ECommerce.IsActive = model.IsActive;
                _ECommerceUnitOfWork.UserRepository.Update(ECommerce);

                var p = await _ECommerceUnitOfWork.PersonRepository.FindByCondition(x => x.Id == model.Person.Id).FirstOrDefaultAsync();
                //model.Person.PhoneNumber = model.Person.PhoneNumber; model.Person.UserId = p.UserId;
                var personEntity = _mapper.Map<Entities.Models.ECommerce.Person>(model.Person);
                model.IsActive = model.IsActive;
                _ECommerceUnitOfWork.PersonRepository.Update(personEntity);
                await _ECommerceUnitOfWork.Save();

                var roles = _ECommerceUnitOfWork.UserRoleRepository.FindByCondition(x => x.UserId == model.Id);
                _ECommerceUnitOfWork.UserRoleRepository.DeleteRange(roles);
                if (model.UserRoles != null)
                {
                    if (!model.UserRoles.Where(x => x.RoleId == 1).Any())
                    {
                        model.UserRoles.Add(new UserRoleDto { RoleId = 1 });
                    }
                    foreach (var item in model.UserRoles)
                    {
                        item.UserId = model.Id;
                    }
                    var rolesEntity = _mapper.Map<List<Entities.Models.ECommerce.UserRole>>(model.UserRoles);
                    _ECommerceUnitOfWork.UserRoleRepository.CreateRange(rolesEntity);
                    await _ECommerceUnitOfWork.Save();
                    model.UserRoles = _mapper.Map<List<UserRoleDto>>(rolesEntity);
                }
                await transaction.CommitAsync();
                var result = _mapper.Map<ECommerceUserDto>(model);
                result.Password = "";
                return result;

            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw ex;
            }
        }
    }
    public async Task<ECommerceUserDto> DeleteUserProfile(ECommerceUserDto model)
    {
        var user = await _ECommerceUnitOfWork.UserRepository.Find(model.Id);
        user.IsActive = false;
        _ECommerceUnitOfWork.UserRepository.Update(user);

        var person = await _ECommerceUnitOfWork.PersonRepository.FindByCondition(x => x.UserId == model.Id).FirstOrDefaultAsync();
        person.IsActive = false;
        _ECommerceUnitOfWork.PersonRepository.Update(person);
        await _ECommerceUnitOfWork.Save();
        return _mapper.Map<ECommerceUserDto>(model);
    }

}
