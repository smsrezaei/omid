using Infrastructure.Shared.Dto.Common;
using Infrastructure.Shared.Dto.Person;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Comment;

public class CommentResponseDto
{
    public long Id { get; set; }

    public long CommentTypeId { get; set; }

    public string CommentText { get; set; } = null!;

    public long EntityId { get; set; }

    public long CreatedUser { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    public bool IsActive { get; set; }
    public long? ParentId { get; set; }
    public string? CreatedUserName { get; set; }
    public long? TagId { get; set; }
    public PersonResponseDto Person { get; set; }
    public CommentTypeDto CommentType { get; set; }
    public Tuple<List<CommentResponseDto>, long> Comments { get;set; }
}
