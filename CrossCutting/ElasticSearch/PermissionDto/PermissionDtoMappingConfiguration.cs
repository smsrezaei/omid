using Infrastructure.Common.ElasticSearch.Contract;
using Infrastructure.Shared.Dto.Permission;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElasticSearch.PermissionDto;

public class PermissionDtoMappingConfiguration : IElasticMappingConfiguration<PermissionDtoDocument>
{
    public string IdPropertyName => nameof(Infrastructure.Shared.Dto.Permission.PermissionDtoDocument.Id);
    public byte NumberOfShards => 1;
    public byte NumberOfReplicas => 3;
    public string IndexName { get; }

    public PermissionDtoMappingConfiguration()
    {
        IndexName = "PermissionDtoDocument".ToLower();
    }
    public PermissionDtoMappingConfiguration(string index)
    {
        IndexName = index.ToLower();
    }

    public PropertiesDescriptor<PermissionDtoDocument> MapPropertiesDescriptor(PropertiesDescriptor<PermissionDtoDocument> descriptor)
    {
        return descriptor
            .Keyword(x => x.Name(n => "PermissionDtoDocument_" + n.Id).Index(true).Normalizer("lowercase"));
    }
}
