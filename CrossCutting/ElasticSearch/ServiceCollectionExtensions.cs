using Elasticsearch.Net;
using ElasticSearch.PermissionDto;
using Infrastructure.Common.ElasticSearch.Contract;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElasticSearch;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddElasticSearchClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IElasticClient>(provider =>
        {
            var connectionString = configuration.GetSection("Connections:Elastic").Value;

            var uris = connectionString.Split(';').Select(x => new Uri(x));

            var pool = new StaticConnectionPool(uris, randomize: false)
            {
                SniffedOnStartup = true,
            };

            var connection = new ConnectionSettings(pool);
#if DEBUG
            connection.EnableDebugMode();
#endif
            var client = new ElasticClient(connection);

            //mappings
            //try{
                client.ApplyMappingConfiguration(connection, new PermissionDtoMappingConfiguration());
            //}catch (Exception ex) { Console.WriteLine("elastic "+ ex.ToString()); }
            return client;
        });

        return services;
    }

    private static IElasticClient ApplyMappingConfiguration<T>(this IElasticClient client, ConnectionSettings connection, IElasticMappingConfiguration<T> configuration) where T : class
    {
        connection.DefaultMappingFor<T>(x =>
            x.IndexName(configuration.IndexName)
                .IdProperty(configuration.IdPropertyName));

        var response = client.LowLevel.Indices.GetMapping<GetMappingResponse>(configuration.IndexName, null);

        if (response is { IsValid: true })
            return client;

        var createResponse = client.Indices.Create(configuration.IndexName, c => c
            .Index<T>()
            .Map<T>(m => m.Properties(configuration.MapPropertiesDescriptor)
                .Dynamic(false))
            .Settings(s =>
                s.NumberOfReplicas(configuration.NumberOfReplicas).NumberOfShards(configuration.NumberOfShards))
        );

        if (!createResponse.IsValid)
            Console.WriteLine ("ELASTIC: unable to create mapping");

        return client;
    }
}
