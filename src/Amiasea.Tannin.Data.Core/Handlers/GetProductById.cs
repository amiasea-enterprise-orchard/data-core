using Microsoft.EntityFrameworkCore;

using Amiasea.Tannin.Contract.Core.Queries;
using Amiasea.Tannin.Contract.Core.Types;
using Amiasea.Tannin.Data.Core;

namespace Amiasea.Tannin.Data.Core.Handlers;

public sealed class GetProductByIdQueryHandler(CoreDbContext db)
{
    public async Task<Product?> HandleAsync(
        GetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        return await db.Products
            .AsNoTracking()
            .Where(product => product.Id == query.Id)
            .Select(product => new Product(
                product.Id,
                product.Name,
                product.Price))
            .SingleOrDefaultAsync(cancellationToken);
    }
}