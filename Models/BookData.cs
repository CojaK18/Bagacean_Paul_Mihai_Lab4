namespace Bagacean_Paul_Mihai_Lab4.Models;

public class BookData
{
    public List<Book> Books { get; set; } = [];
    public IEnumerable<Category> Categories => Books.SelectMany(b => b.BookCategories)
        .Select(link => link.Category).DistinctBy(c => c.ID);
}
