using Elasticsearch.Net;
using Infrastructure.Common.ElasticSearch.Contract;
using Infrastructure.Common.ElasticSearch.Model;
using Nest;
using System.Collections.Generic;
using System.Drawing.Printing;

namespace ElasticSearch;

public abstract class RepositoryBase<TDocument> : IRepositoryBase<TDocument>
    where TDocument : DocumentBase
{
    private readonly IElasticClient _client;

    protected RepositoryBase(IElasticClient client)
    {
        _client = client;
    }

    public async Task AddAsync(TDocument entity, CancellationToken cancellationToken, bool refreshImmediately = true)
    {
        TDocument document = entity;

        Func<CreateDescriptor<TDocument>, ICreateRequest<TDocument>> selector =
            refreshImmediately ?
            x => x.Id(document.Id).Refresh(Refresh.True) :
            x => x.Id(document.Id);

        var response = await _client.CreateAsync(document, selector, cancellationToken);

        EnsureRequestSuccess(response);
    }

    public async Task DeleteAsync(TDocument entity, CancellationToken cancellationToken, bool refreshImmediately = true)
    {

        TDocument document = entity;

        document.DeletedAt= DateTime.Now;
        document.IsDeleted= true;

        Func<UpdateDescriptor<TDocument, TDocument>, IUpdateRequest<TDocument, TDocument>> selector =
            refreshImmediately ?
            update => update.Doc(document).Refresh(Refresh.True) :
            update => update.Doc(document);

        UpdateResponse<TDocument> response = await _client.UpdateAsync<TDocument>(entity.Id, selector, cancellationToken);

        EnsureRequestSuccess(response);
    }

    public async Task UpdateAsync(TDocument entity, CancellationToken cancellationToken, bool refreshImmediately = true)
    {
        TDocument document = entity;

        Func<UpdateDescriptor<TDocument, TDocument>, IUpdateRequest<TDocument, TDocument>> selector =
            refreshImmediately ?
            update => update.Doc(document).Refresh(Refresh.True) :
            update => update.Doc(document);

        UpdateResponse<TDocument> response = await _client.UpdateAsync<TDocument>(entity.Id, selector, cancellationToken);

        EnsureRequestSuccess(response);
    }

    public async Task<TDocument> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var response = await _client.GetAsync<TDocument>(new DocumentPath<TDocument>(id), ct: cancellationToken);

        EnsureRequestSuccess(response);

        if (response.Source.IsDeleted)
            throw new Exception($"Unable to find {typeof(TDocument).Name} entity with the given id('{id}').");

        return response.Source;
    }
    public async Task<TDocument> GetAsync(long id, CancellationToken cancellationToken)
    {
        var response = await _client.GetAsync<TDocument>(new DocumentPath<TDocument>(id), ct: cancellationToken);

        //EnsureRequestSuccess(response);

        //if (response.Source.IsDeleted)
        //    throw new Exception($"Unable to find {typeof(TDocument).Name} entity with the given id('{id}').");

        return response.Source;
    }

    public async Task<List<TDocument>> GetAllAsync( CancellationToken cancellationToken)
    {
        var result = new List<TDocument>(); 
        var ids = new List<long>();
        for (int i = 0; i < 1000; i++) {
            ids.Add(i);
        }

        var response = _client.GetMany<TDocument>(ids);

        foreach (var item in response) {
            if (item.Source!= null)
                result.Add(item.Source);
        }

        //EnsureRequestSuccess(response);

        //if (response.Source.IsDeleted)
        //    throw new Exception($"Unable to find {typeof(TDocument).Name} entity with the given id('{id}').");

        return result;
    }

    private void EnsureRequestSuccess(IElasticsearchResponse response)
    {
        if (response.ApiCall?.HttpStatusCode == 404)
            throw new Exception($"Unable to find {typeof(TDocument).Name} entity with the given id.");

        if (response.ApiCall?.HttpStatusCode != 200 && response.ApiCall?.HttpStatusCode != 201)
        {
            if (response.ApiCall != null)
            {
                var ex = new Exception(response.ApiCall?.OriginalException?.Message, response.ApiCall?.OriginalException);
                if (response.ApiCall.OriginalException is ElasticsearchClientException elasticClientException)
                {
                    ex.Data.Add("DebugInformation", elasticClientException.DebugInformation);
                    if (elasticClientException.FailureReason.HasValue)
                        ex.Data.Add("FailureReason", elasticClientException.FailureReason.Value);
                }
                throw ex;
            }
        }
    }
}