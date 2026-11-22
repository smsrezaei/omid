namespace Infrastructure.Contracts;

public interface IGenericService<TEntityIn, TEntityOut> where TEntityIn : class where TEntityOut : class
{
    public Task<Tuple<List<TEntityOut>, long>> Get(int pageNo, int pageCount);
    public Task<TEntityOut> GetById(long id);
    public Task<TEntityOut> Create(TEntityIn model);
    public Task<TEntityOut> Update(TEntityIn model);
    public Task<TEntityOut> Delete(TEntityIn model);
    public Task Patch(string propertyName, object value, long id);
}
