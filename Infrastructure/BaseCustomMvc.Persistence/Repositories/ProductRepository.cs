/**
 * Repository implementation for Product aggregate.
 *
 * <p>Inherits all CRUD operations from base Repository.
 * Add domain-specific query methods here if needed.</p>
 */
namespace BaseCustomMvc.Persistence.Repositories;

using BaseCustomMvc.Application.Common.ApplicationServices.Repositories;
using BaseCustomMvc.Domain.AggregatesModels.Products;
using BaseCustomMvc.Persistence.Common;
using BaseCustomMvc.Persistence.DatabaseContext;


public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}
