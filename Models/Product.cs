namespace ProductCategoryCRUD.Models
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string? CategoryName { get; set; }
        //Thuoc tinh dieu huong (1 Category co nhieu Product)
        public List<Product>? Products { get; set; }
    }
}