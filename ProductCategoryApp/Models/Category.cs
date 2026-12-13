using System.ComponentModel.DataAnnotations;

namespace ProductCategoryApp.Models;

public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<Product> Products { get; set; } = new();  //В класс категорий добавляем список товаров

}