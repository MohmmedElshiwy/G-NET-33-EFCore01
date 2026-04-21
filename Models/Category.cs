using System.ComponentModel.DataAnnotations;

namespace G_NET_33_EFCore01.Models;

public class Category
{

    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }
    public List<Book> Books { get; set; } = new List<Book>();

}



