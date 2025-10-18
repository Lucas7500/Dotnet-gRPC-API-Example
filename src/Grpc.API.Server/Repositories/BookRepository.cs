namespace Grpc.API.Server.Repositories
{
    internal class BookRepository
    {
        private readonly List<Models.Book> _books =
        [
            new Models.Book(1, "The Great Gatsby", new Models.Author(1, "F. Scott Fitzgerald", new DateTime(1896, 9, 24)), 10.99m),
            new Models.Book(2, "To Kill a Mockingbird", new Models.Author(2, "Harper Lee", new DateTime(1926, 4, 28)), 7.99m),
            new Models.Book(3, "1984", new Models.Author(3, "George Orwell", new DateTime(1903, 6, 25)), 8.99m),
        ];

        public IEnumerable<Models.Book> GetAllBooks() => _books;

        public Models.Book? GetBookById(int id) => _books.FirstOrDefault(b => b.Id == id);
    }
}
