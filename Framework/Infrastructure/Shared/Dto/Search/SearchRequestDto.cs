using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Search
{
    public class SearchRequestDto
    {
        public long Id { get; set; }
        public long Type { get; set; }
        public string Name { get; set; }
    }
}
