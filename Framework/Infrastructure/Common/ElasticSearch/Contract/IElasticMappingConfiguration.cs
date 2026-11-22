using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Common.ElasticSearch.Contract;

public interface IElasticMappingConfiguration<TModel> where TModel : class
{
    string IdPropertyName { get; }

    public byte NumberOfShards { get; }

    public byte NumberOfReplicas { get; }

    string IndexName { get; }

    PropertiesDescriptor<TModel> MapPropertiesDescriptor(PropertiesDescriptor<TModel> descriptor);
}
