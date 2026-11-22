using Infrastructure.Common.ElasticSearch.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Common.ElasticSearch.Contract;

public interface IRepositoryBase<TDocument> where TDocument : DocumentBase
{
    Task AddAsync(TDocument entity, CancellationToken cancellationToken, bool refreshImmediately = true);
    Task UpdateAsync(TDocument entity, CancellationToken cancellationToken, bool refreshImmediately = true);
    Task DeleteAsync(TDocument entity, CancellationToken cancellationToken, bool refreshImmediately = true);
    Task<TDocument> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<TDocument> GetAsync(long id, CancellationToken cancellationToken);
    Task<List<TDocument>> GetAllAsync(CancellationToken cancellationToken);
}