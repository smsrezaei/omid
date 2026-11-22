using AutoMapper;
using CsvHelper;
using CsvHelper.Configuration;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto.Comment;
using Infrastructure.Shared.Dto.Common;
using Infrastructure.Shared.Dto.Person;
using Microsoft.EntityFrameworkCore;
using Repository.ECommerce.UnitOfWork;
using System.Globalization;

namespace Service.Comment;

public class CommentService : ICommentService
{
    private readonly IECommerceUnitOfWork _BiUnitOfWork;
    private readonly IMapper _mapper;
    public CommentService(IECommerceUnitOfWork BiUnitOfWork, IMapper mapper)
    {
        _BiUnitOfWork = BiUnitOfWork;
        _mapper = mapper;
    }
    public async Task<Tuple<List<CommentResponseDto>, long>> Get(int pageNo, int pageCount)
    {
        return new Tuple<List<CommentResponseDto>, long>
            (
            _mapper.Map<List<CommentResponseDto>>(
            _BiUnitOfWork.CommentRepository.FindByCondition(x => x.ParentId == null && x.IsActive == true).Skip((pageNo) * pageCount).Take(pageCount).ToList())
            ,
            _BiUnitOfWork.CommentRepository.FindByCondition(x => x.ParentId == null && x.IsActive == true).Count()
            );
    }
    public async Task<CommentResponseDto> GetById(long id)
    {
        return _mapper.Map<CommentResponseDto>(
            await _BiUnitOfWork.CommentRepository.Find(id));
    }
    public async Task<Tuple<List<CommentResponseDto>, long>> GetByCommentTypeId(long id)
    {
        return new Tuple<List<CommentResponseDto>, long>
            (
            _mapper.Map<List<CommentResponseDto>>(
            _BiUnitOfWork.CommentRepository.FindByCondition(x => x.CommentTypeId == id && x.ParentId == null && x.IsActive == true).ToList())
            ,
            _BiUnitOfWork.CommentRepository.FindByCondition(x => x.CommentTypeId == id && x.ParentId == null && x.IsActive == true).Count());
    }
    public async Task<Tuple<List<CommentResponseDto>, long>> GetByCommentTypeAndEntityIdWithPersonPaginated(long typeId, long entityId, int pageNo, int pageCount)
    {
        var query = from comment in _BiUnitOfWork.CommentRepository.FindAll()
                    join user in _BiUnitOfWork.UserRepository.FindAll() on comment.CreatedUser equals user.Id
                    join person in _BiUnitOfWork.PersonRepository.FindAll() on user.Id equals person.UserId
                    select new CommentResponseDto
                    {
                        Id = comment.Id,
                        CreatedUser = comment.CreatedUser,
                        CreatedDate = comment.CreatedDate,
                        CommentText = comment.CommentText,
                        CommentTypeId = comment.CommentTypeId,
                        EntityId = entityId,
                        IsActive = comment.IsActive,
                        Person = _mapper.Map<PersonResponseDto>(person)
                    };
        var data = await query.Where(x => x.CommentTypeId == typeId && x.EntityId == entityId && x.IsActive == true).Skip((pageNo) * pageCount).Take(pageCount).ToListAsync();
        var count = _BiUnitOfWork.CommentRepository.FindByCondition(x => x.CommentTypeId == typeId && x.EntityId == entityId && x.IsActive == true).Count();
        var result = new Tuple<List<CommentResponseDto>, long>(data, count);
        return result;
    }
    public async Task<Tuple<List<CommentResponseDto>, long>> GetAllByCommentTypeAndEntityIdWithPersonPaginated(long typeId, long entityId, int pageNo, int pageCount)
    {
        var query = from comment in _BiUnitOfWork.CommentRepository.FindAll()
                    join user in _BiUnitOfWork.UserRepository.FindAll() on comment.CreatedUser equals user.Id
                    join person in _BiUnitOfWork.PersonRepository.FindAll() on user.Id equals person.UserId
                    select new CommentResponseDto
                    {
                        Id = comment.Id,
                        CreatedUser = comment.CreatedUser,
                        CreatedDate = comment.CreatedDate,
                        CommentText = comment.CommentText,
                        CommentTypeId = comment.CommentTypeId,
                        EntityId = entityId,
                        IsActive = comment.IsActive,
                        Person = _mapper.Map<PersonResponseDto>(person)
                    };
        var data = await query.Where(x => x.CommentTypeId == typeId && x.EntityId == entityId).Skip((pageNo) * pageCount).Take(pageCount).ToListAsync();
        var count = _BiUnitOfWork.CommentRepository.FindByCondition(x => x.CommentTypeId == typeId && x.EntityId == entityId).Count();
        var result = new Tuple<List<CommentResponseDto>, long>(data, count);
        return result;
    }
    public async Task<Tuple<List<CommentResponseDto>, long>> GetAllWithPersonPaginated(int pageNo, int pageCount)
    {
        var query = from comment in _BiUnitOfWork.CommentRepository.FindAll()
                    join user in _BiUnitOfWork.UserRepository.FindAll() on comment.CreatedUser equals user.Id
                    join person in _BiUnitOfWork.PersonRepository.FindAll() on user.Id equals person.UserId
                    join commenttype in _BiUnitOfWork.CommentTypeRepository.FindAll() on comment.CommentTypeId equals commenttype.Id
                    select new CommentResponseDto
                    {
                        Id = comment.Id,
                        CreatedUser = comment.CreatedUser,
                        CreatedDate = comment.CreatedDate,
                        CommentText = comment.CommentText,
                        CommentTypeId = comment.CommentTypeId,
                        EntityId = comment.EntityId,
                        IsActive = comment.IsActive,
                        Person = _mapper.Map<PersonResponseDto>(person),
                        CommentType = _mapper.Map<CommentTypeDto>(commenttype)

                    };
        var data = await query.Skip((pageNo) * pageCount).Take(pageCount).ToListAsync();
        var count = _BiUnitOfWork.CommentRepository.FindAll().Count();
        var result = new Tuple<List<CommentResponseDto>, long>(data, count);
        return result;
    }
    public async Task<Tuple<List<CommentResponseDto>, long>> GetByParentId(long parentId, int pageNo, int pageCount)
    {
        var query = from comment in _BiUnitOfWork.CommentRepository.FindAll()
                    join user in _BiUnitOfWork.UserRepository.FindAll() on comment.CreatedUser equals user.Id
                    join person in _BiUnitOfWork.PersonRepository.FindAll() on user.Id equals person.UserId
                    where comment.IsActive == true && comment.ParentId == parentId
                    select new CommentResponseDto
                    {
                        Id = comment.Id,
                        CreatedUser = comment.CreatedUser,
                        CreatedDate = comment.CreatedDate,
                        CommentText = comment.CommentText,
                        CommentTypeId = comment.CommentTypeId,
                        EntityId = comment.EntityId,
                        IsActive = comment.IsActive,
                        Person = _mapper.Map<PersonResponseDto>(person)
                    };
        var data = await query.Skip((pageNo) * pageCount).Take(pageCount).ToListAsync();
        var count = _BiUnitOfWork.CommentRepository.FindByCondition(x => x.ParentId == parentId && x.IsActive == true).Count();
        var result = new Tuple<List<CommentResponseDto>, long>(data, count);
        return result;
    }
    public async Task<Tuple<List<CommentResponseDto>, long>> GetByCommentTypeAndEntityIdWithChild(long typeId, long entityId, int pageNo, int pageCount, int childCount)
    {
        if (pageCount > 10) throw new Exception("Validation Exception : Argument Exception : pageCount is too large.");
        if (childCount > 10) throw new Exception("Validation Exception : Argument Exception : childCount is too large.");

        var query = from comment in _BiUnitOfWork.CommentRepository.FindAll()
                    join user in _BiUnitOfWork.UserRepository.FindAll() on comment.CreatedUser equals user.Id
                    join person in _BiUnitOfWork.PersonRepository.FindAll() on user.Id equals person.UserId
                    where comment.IsActive == true && comment.ParentId == null && comment.CommentTypeId == typeId && comment.EntityId == entityId
                    select new CommentResponseDto
                    {
                        Id = comment.Id,
                        CreatedUser = comment.CreatedUser,
                        CreatedDate = comment.CreatedDate,
                        CommentText = comment.CommentText,
                        CommentTypeId = comment.CommentTypeId,
                        EntityId = entityId,
                        IsActive = comment.IsActive,
                        Person = _mapper.Map<PersonResponseDto>(person)
                    };
        var data = await query.Skip((pageNo) * pageCount).Take(pageCount).ToListAsync();
        var count = _BiUnitOfWork.CommentRepository.FindByCondition(x => x.CommentTypeId == typeId && x.EntityId == entityId && x.IsActive == true).Count();

        foreach (var item in data)
        {
            item.Comments = await this.GetByParentId(item.Id, 0, childCount);
            if (item.Person.PhoneNumber != null)
                item.Person.PhoneNumber = item.Person.PhoneNumber.Substring(0, 6) + "***" + item.Person.PhoneNumber.Substring(item.Person.PhoneNumber.Length - 3);
        }

        var result = new Tuple<List<CommentResponseDto>, long>(data, count);
        return result;
    }
    public async Task<CommentResponseDto> GetCommentByEntityTypeAndEntityIdAndUserId(long typeId, long entityId, long userId)
    {
        var result = _BiUnitOfWork.CommentRepository.FindAll()
            .Where(x => x.EntityId == entityId && x.CommentTypeId == typeId && x.CreatedUser == userId).FirstOrDefault();
        return _mapper.Map<CommentResponseDto>(result);
    }
    public async Task<Tuple<List<CommentResponseDto>, long>> CommentSearch(CommentFilterRequestDto model, int pageNo, int pageCount)
    {
        var result = from comment in _BiUnitOfWork.CommentRepository.FindAll()/*.Where(i => i.CommentTypeId == 3)*/
                     join user in _BiUnitOfWork.UserRepository.FindAll() on comment.CreatedUser equals user.Id
                     join person in _BiUnitOfWork.PersonRepository.FindAll() on user.Id equals person.UserId
                     join commenttype in _BiUnitOfWork.CommentTypeRepository.FindAll() on comment.CommentTypeId equals commenttype.Id
                     //join tag in _BiUnitOfWork.TagRepository.FindAll().DefaultIfEmpty() on comment.TagId equals tag.Id
                     join ReplyComment in _BiUnitOfWork.CommentRepository.FindAll() on comment.Id equals ReplyComment.ParentId into replyComments
                     from replyComment in replyComments.DefaultIfEmpty()
                     select new CommentResponseDto
                     {
                         Id = comment.Id,
                         CreatedUser = comment.CreatedUser,
                         CreatedDate = comment.CreatedDate,
                         CommentText = comment.CommentText,
                         CommentTypeId = comment.CommentTypeId,
                         EntityId = comment.EntityId,
                         IsActive = comment.IsActive,
                         ParentId = comment.ParentId,
                         Person = _mapper.Map<PersonResponseDto>(person),
                         CommentType = _mapper.Map<CommentTypeDto>(commenttype),
                         Comments = new Tuple<List<CommentResponseDto>, long>(
                     replyComment != null
                         ? new List<CommentResponseDto> { _mapper.Map<CommentResponseDto>(replyComment) }
                         : new List<CommentResponseDto>(),
                     0)
                     };
        if (model.Id != null)
        {
            result = result.Where(x => x.Id == model.Id);
        }
        if (model.CommentTypeId != null)
        {
            result = result.Where(x => x.CommentTypeId == model.CommentTypeId);
        }
        if (model.CommentText != null)
        {
            result = result.Where(x => x.CommentText.Contains(model.CommentText));
        }
        if (model.EntityId != null)
        {
            result = result.Where(x => x.EntityId == model.EntityId);
        }
        if (model.CreatedUser != null)
        {
            result = result.Where(x => x.CreatedUser == model.CreatedUser);
        }
        if (model.CreatedDate != null)
        {
            result = result.Where(x => x.CreatedDate.Date == model.CreatedDate.Value.Date);
        }
        if (model.CreatedDateFrom != null)
        {
            result = result.Where(x => x.CreatedDate.Date >= model.CreatedDateFrom.Value.Date);
        }
        if (model.CreatedDateTo != null)
        {
            result = result.Where(x => x.CreatedDate.Date <= model.CreatedDateTo.Value.Date);
        }
        if (model.IsActive != null)
        {
            result = result.Where(x => x.IsActive == model.IsActive);
        }
        if (model.ParentId != null)
        {
            result = result.Where(x => x.ParentId == model.ParentId);
        }
        if (model.CreatedUserName != null)
        {
            result = result.Where(x => x.CreatedUserName == model.CreatedUserName);
        }
        if (model.SortOrder != null)
        {
            var ascDesc = "ASC";
            if (model.SortOrder.Contains("DESC")) ascDesc = "DESC";
            model.SortOrder = model.SortOrder.Replace("ASC", "").Replace("DESC", "").Replace(" ", "");

            if (model.SortOrder == "Id" && ascDesc == "ASC") result = result.OrderBy(x => x.Id);
            if (model.SortOrder == "Id" && ascDesc == "DESC") result = result.OrderByDescending(x => x.Id);

            if (model.SortOrder == "CommentTypeId" && ascDesc == "ASC") result = result.OrderBy(x => x.CommentTypeId);
            if (model.SortOrder == "CommentTypeId" && ascDesc == "DESC") result = result.OrderByDescending(x => x.CommentTypeId);

            if (model.SortOrder == "CommentText" && ascDesc == "ASC") result = result.OrderBy(x => x.CommentText);
            if (model.SortOrder == "CommentText" && ascDesc == "DESC") result = result.OrderByDescending(x => x.CommentText);

            if (model.SortOrder == "EntityId" && ascDesc == "ASC") result = result.OrderBy(x => x.EntityId);
            if (model.SortOrder == "EntityId" && ascDesc == "DESC") result = result.OrderByDescending(x => x.EntityId);

            if (model.SortOrder == "CreatedUser" && ascDesc == "ASC") result = result.OrderBy(x => x.CreatedUser);
            if (model.SortOrder == "CreatedUser" && ascDesc == "DESC") result = result.OrderByDescending(x => x.CreatedUser);

            if (model.SortOrder == "IsActive" && ascDesc == "ASC") result = result.OrderBy(x => x.IsActive);
            if (model.SortOrder == "IsActive" && ascDesc == "DESC") result = result.OrderByDescending(x => x.IsActive);

            if (model.SortOrder == "ParentId" && ascDesc == "ASC") result = result.OrderBy(x => x.ParentId);
            if (model.SortOrder == "ParentId" && ascDesc == "DESC") result = result.OrderByDescending(x => x.ParentId);

            if (model.SortOrder == "CreatedUserName" && ascDesc == "ASC") result = result.OrderBy(x => x.CreatedUserName);
            if (model.SortOrder == "CreatedUserName" && ascDesc == "DESC") result = result.OrderByDescending(x => x.CreatedUserName);
        }
        var count = result.Count();
        var data = await result.Skip((pageNo) * pageCount).Take(pageCount).ToListAsync();
        var data2 = _mapper.Map<List<CommentResponseDto>>(data);
        foreach (var item in data2)
        {
            item.Comments = new Tuple<List<CommentResponseDto>, long>(item.Comments.Item1, item.Comments.Item1.Count());
        }

        var response = new Tuple<List<CommentResponseDto>, long>(data2, count);
        return response;
    }
    public async Task<string> CommentSearchCSV(CommentFilterRequestDto model, int pageNo, int pageCount)
    {
        var ECommerce = await this.CommentSearch(model, pageNo, pageCount);
        var records = ECommerce.Item1;
        using (var writer = new StringWriter())
        using (var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)))
        {
            csv.WriteRecords(records);
            return writer.ToString();
        }
    }
    public async Task<CommentResponseDto> Create(CommentRequestDto model)
    {
        var entity = _mapper.Map<Entities.Models.ECommerce.Comment>(model);
        _BiUnitOfWork.CommentRepository.Create(entity);
        await _BiUnitOfWork.Save();
        return _mapper.Map<CommentResponseDto>(entity);
    }
    public async Task<CommentResponseDto> Update(CommentRequestDto model)
    {
        var entity = _mapper.Map<Entities.Models.ECommerce.Comment>(model);
        _BiUnitOfWork.CommentRepository.Update(entity);
        await _BiUnitOfWork.Save();
        return _mapper.Map<CommentResponseDto>(entity);
    }
    public async Task<CommentResponseDto> Delete(CommentRequestDto model)
    {
        var entity = _mapper.Map<Entities.Models.ECommerce.Comment>(model);
        _BiUnitOfWork.CommentRepository.Delete(entity);
        await _BiUnitOfWork.Save();
        return _mapper.Map<CommentResponseDto>(entity);
    }
}
