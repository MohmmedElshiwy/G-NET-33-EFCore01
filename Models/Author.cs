using System.ComponentModel.DataAnnotations;

namespace G_NET_33_EFCore01.Models;

public class Author
{
    public int Id { get; set; }
    public string FName { get; set; }
    public string LName { get; set; }
    public string Email { get; set; }
    public string Bio { get; set; }
    public DateTime BirthDate { get; set; }

    public List<Book> Books { get; set; } = new List<Book>();

}
