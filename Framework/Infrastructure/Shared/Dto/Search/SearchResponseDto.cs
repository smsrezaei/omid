using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Search
{
    public class SearchResponseDto
    {
        public long Id { get; set; }

        public string Name { get; set; }
        public long ViewCount { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public long LikeCount { get; set; }
        public long CategoryCategoryId { get; set; }
        public string Path { get; set; }
        public string PictureUrl { get; set; }
        public int? Duration { get; set; }
        public string Summary { get; set; }
        public long? SortOrder { get; set; }
        public string SeoUrlSlug { get; set; }
        public string? FriendlyToken { get; set; }
        public string Type { get; set; }
    }
}
