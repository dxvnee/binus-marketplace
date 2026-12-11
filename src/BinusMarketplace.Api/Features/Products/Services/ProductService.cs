using BinusMarketplace.Api.Data.Entities;

namespace BinusMarketplace.Api.Features.Products.Services;



public class ProductService(AppDbContext db, ICurrentUser current, IFileStorage storage) : IProductService
{
    public Task<PagedResult<ProductListItemDto>> GetMarketplaceAsync(ProductQuery query)
    {
        var me = current.Id;
        return PageAsync(db.Products.Where(p => !p.IsSold && p.SellerId != me), query);
    }

    public Task<PagedResult<ProductListItemDto>> GetMineAsync(ProductQuery query)
    {
        var me = current.Id;
        return PageAsync(db.Products.Where(p => p.SellerId == me), query);
    }

    public async Task<ProductDetailDto> GetByIdAsync(int id)
    {
        var p = await db.Products.AsNoTracking()
                    .Include(x => x.Images).Include(x => x.Seller)
                    .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw AppException.NotFound("Produk tidak ditemukan");

        var isOwner = p.SellerId == current.Id;
        if (p.IsSold && !isOwner) throw AppException.NotFound("Produk tidak ditemukan");

        var images = p.Images.OrderBy(i => i.SortOrder).Select(i => new ProductImageDto(i.Id, i.FilePath)).ToList();
        var seller = isOwner ? null : new SellerInfoDto(p.Seller.Id, p.Seller.DisplayName(), p.Seller.PhotoPath, p.Seller.LastActiveAt);
        return new ProductDetailDto(p.Id, p.Name, p.Price, p.Description, p.IsSold, isOwner, images, seller);
    }

    // ---------- Command ----------
    public async Task<int> CreateAsync(CreateProductRequest r)
    {
        await ValidateImagesAsync(r.Images, r.Images.Count);

        var product = new Product
        {
            SellerId = current.Id,
            Name = r.Name.Trim(),
            Price = r.Price!.Value,
            Description = r.Description.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var saved = new List<string>();
        try
        {
            for (var i = 0; i < r.Images.Count; i++)
            {
                var path = await storage.SaveAsync(r.Images[i], "products");
                saved.Add(path);
                product.Images.Add(new ProductImage { FilePath = path, SortOrder = i });
            }
            db.Products.Add(product);
            await db.SaveChangesAsync();
        }
        catch
        {
            saved.ForEach(storage.Delete); // rollback file fisik bila DB gagal
            throw;
        }
        return product.Id;
    }

    public async Task UpdateAsync(int id, UpdateProductRequest r)
    {
        var product = await FindOwnedAsync(id);

        var keep = product.Images.Where(i => r.KeepImageIds.Contains(i.Id)).ToList();
        var remove = product.Images.Except(keep).ToList();
        await ValidateImagesAsync(r.NewImages, keep.Count + r.NewImages.Count);

        var saved = new List<string>();
        try
        {
            var order = keep.Count == 0 ? 0 : keep.Max(i => i.SortOrder) + 1;
            foreach (var file in r.NewImages)
            {
                var path = await storage.SaveAsync(file, "products");
                saved.Add(path);
                product.Images.Add(new ProductImage { FilePath = path, SortOrder = order++ });
            }

            db.ProductImages.RemoveRange(remove);
            product.Name = r.Name.Trim();
            product.Price = r.Price!.Value;
            product.Description = r.Description.Trim();
            product.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }
        catch
        {
            saved.ForEach(storage.Delete);
            throw;
        }
        remove.ForEach(i => storage.Delete(i.FilePath));
    }

    public async Task DeleteAsync(int id)
    {
        var product = await FindOwnedAsync(id);
        var paths = product.Images.Select(i => i.FilePath).ToList();
        db.Products.Remove(product);
        await db.SaveChangesAsync();
        paths.ForEach(storage.Delete);
    }

    public async Task MarkAsSoldAsync(int id)
    {
        var product = await FindOwnedAsync(id);
        product.IsSold = true;
        product.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    private static async Task<PagedResult<ProductListItemDto>> PageAsync(IQueryable<Product> source, ProductQuery q)
    {
        var search = q.Search?.Trim();
        if (!string.IsNullOrEmpty(search)) source = source.Where(p => p.Name.Contains(search));

        var capped = source.AsNoTracking()
            .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
            .Take(AppConstants.MaxSearchResults);

        var page = Math.Max(1, q.Page);
        var size = Math.Clamp(q.PageSize, 1, AppConstants.MaxPageSize);
        var total = await capped.CountAsync();

        var items = await capped.Skip((page - 1) * size).Take(size)
            .Select(p => new ProductListItemDto(
                p.Id, p.Name, p.Price,
                p.Images.OrderBy(i => i.SortOrder).Select(i => i.FilePath).FirstOrDefault(),
                p.IsSold))
            .ToListAsync();

        return new PagedResult<ProductListItemDto>(items, page, size, total, (int)Math.Ceiling(total / (double)size));
    }

    private async Task<Product> FindOwnedAsync(int id)
    {
        var product = await db.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id)
                        ?? throw AppException.NotFound("Produk tidak ditemukan");
        if (product.SellerId != current.Id)
            throw AppException.Forbidden("Anda tidak memiliki akses ke produk ini");
        return product;
    }

    private static async Task ValidateImagesAsync(List<IFormFile> newFiles, int totalCount)
    {
        if (totalCount < 1) throw AppException.BadRequest("Minimal 1 foto produk");
        if (totalCount > AppConstants.MaxProductImages) throw AppException.BadRequest("Maksimal 10 foto produk");
        foreach (var file in newFiles)
            await ImageRules.ValidateAsync(file, AppConstants.MaxProductImageBytes);
    }
}
