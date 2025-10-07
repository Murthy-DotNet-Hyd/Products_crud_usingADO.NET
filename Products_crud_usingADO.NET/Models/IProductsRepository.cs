namespace Products_crud_usingADO.NET.Models
{
    public interface IProductsRepository
    {
        List<Product> GetAll();
        Product GetById(int id);
        void Add(Product item);
        void Update(Product item);
        void Delete(int id);
    }
}
