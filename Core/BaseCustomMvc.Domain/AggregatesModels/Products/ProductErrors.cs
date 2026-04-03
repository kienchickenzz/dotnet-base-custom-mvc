namespace BaseCustomMvc.Domain.AggregatesModels.Products;

using BaseCustomMvc.Domain.Primitives;


public static class ProductErrors
{
    public static Error NotFound = new(
        "Product.NotFound",
        "Product not found!");
}
