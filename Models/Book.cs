
using System.ComponentModel.DataAnnotations;

namespace G_NET_33_EFCore01.Models;

public class Book
{
    public int Id { get; set; }

    public string ISBN { get; set; }
    public string Title { get; set; }

    public decimal Price { get; set; }

    public int AuthorId { get; set; }
    public Author Author { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }

    public int Pages { get; set; }
    public DateTime Date { get; set; }
    public int InStock { get; set; }
}
