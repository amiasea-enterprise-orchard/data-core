using GreenDonut.Data;
using HotChocolate.Types.Pagination;
using Microsoft.EntityFrameworkCore;

using Amiasea.Tannin.Contract.Core.Queries;
using Amiasea.Tannin.Contract.Core.Types;

namespace Amiasea.Tannin.Data.Core.Handlers;

public sealed class GetProductsQueryHandler(CoreDbContext db)
{
  public async Task<PageConnection<Product>> HandleAsync(
      GetProductsQuery query,
      CancellationToken cancellationToken)
  {
    return await db.Products
        .AsNoTracking()
        .OrderBy(product => product.Id)
        .Select(product => new Product(
            product.Id,
            product.Name,
            product.Price))
        .ToPageAsync(query.Args, cancellationToken);
  }
}