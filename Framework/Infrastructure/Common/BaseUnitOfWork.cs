using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Common;

public abstract class BaseUnitOfWork<TContext> : IDisposable where TContext : DbContext
{
    protected readonly TContext context;
    private bool disposed = false;
    public BaseUnitOfWork(TContext context)
    {
        this.context = context;
    }

    public virtual async Task<int> Save(CancellationToken token = default)
    {
        var entries = context.ChangeTracker.Entries();

        var res = await context.SaveChangesAsync(token);
        return res;

    }
    public virtual DbContext GetDbContext()
    {
        return context;
    }
    protected virtual void Dispose(bool disposing)
    {
        if (!disposed)
        {
            if (disposing)
            {
                context.Dispose();
            }
        }
        disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
    }
}
