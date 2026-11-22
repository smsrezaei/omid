using Infrastructure.Shared.Dto.Comment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Service;

public interface ICommentService
{
    public Task<Tuple<List<CommentResponseDto>, long>> Get(int pageNo, int pageCount);
    public Task<CommentResponseDto> GetById(long id);
    public Task<Tuple<List<CommentResponseDto>, long>> GetByCommentTypeId(long id);
    public Task<Tuple<List<CommentResponseDto>, long>> GetByCommentTypeAndEntityIdWithPersonPaginated(long typeId, long entityId, int pageNo, int pageCount);
    public Task<Tuple<List<CommentResponseDto>, long>> GetByParentId(long parentId, int pageNo, int pageCount);
    public Task<Tuple<List<CommentResponseDto>, long>> GetByCommentTypeAndEntityIdWithChild(long typeId, long entityId, int pageNo, int pageCount, int childCount);
    public Task<Tuple<List<CommentResponseDto>, long>> GetAllByCommentTypeAndEntityIdWithPersonPaginated(long typeId, long entityId, int pageNo, int pageCount);
    public Task<Tuple<List<CommentResponseDto>, long>> GetAllWithPersonPaginated(int pageNo, int pageCount);
    public Task<CommentResponseDto> GetCommentByEntityTypeAndEntityIdAndUserId(long typeId, long entityId, long userId);
    public Task<Tuple<List<CommentResponseDto>, long>> CommentSearch(CommentFilterRequestDto model, int pageNo, int pageCount);
    public Task<string> CommentSearchCSV(CommentFilterRequestDto model, int pageNo, int pageCount);
    public Task<CommentResponseDto> Create(CommentRequestDto model);
    public Task<CommentResponseDto> Update(CommentRequestDto model);
    public Task<CommentResponseDto> Delete(CommentRequestDto model);
}
