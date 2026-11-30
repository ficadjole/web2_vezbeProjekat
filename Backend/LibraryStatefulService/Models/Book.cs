using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryStatefulService.NewFolder
{
    [Table("Books")]
    public class Book
    {
        public string Id { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public double Price { get; set; }

        public int Quantity { get; set; }

        public int Reserved { get; set; }

        public Book(string id, string title, string author, double price, int quantity, int reserved)
        {
            Id = id;
            Title = title;
            Author = author;
            Price = price;
            Quantity = quantity;
            Reserved = reserved;
        }
    }
}
