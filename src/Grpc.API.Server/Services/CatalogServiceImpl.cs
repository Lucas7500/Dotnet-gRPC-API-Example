using Google.Protobuf.WellKnownTypes;
using Grpc.API.Server.Repositories;
using Grpc.Core;

namespace Grpc.API.Server.Services
{
    internal class CatalogServiceImpl : CatalogService.CatalogServiceBase
    {
        private readonly BookRepository _bookRepository;

        public CatalogServiceImpl(BookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public override async Task ListBooks(
            Empty request,
            IServerStreamWriter<Book> responseStream,
            ServerCallContext context)
        {
            var books = _bookRepository.GetAllBooks();

            foreach (var book in books)
            {
                var bookMessage = new Book
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = new Author
                    {
                        Id = book.Author.Id,
                        Name = book.Author.Name,
                        BirthDate = Timestamp.FromDateTime(book.Author.BirthDate.ToUniversalTime())
                    },
                    Price = (double)book.Price
                };

                await responseStream.WriteAsync(bookMessage);
            }
        }

        public override Task<Book> GetBook(GetBookRequest request, ServerCallContext context)
        {
            var searchedBook = _bookRepository.GetBookById(request.Id)
                ?? throw new RpcException(new Status(StatusCode.NotFound, $"Book with ID {request.Id} not found."));

            var bookMessage = new Book
            {
                Id = searchedBook.Id,
                Title = searchedBook.Title,
                Author = new Author
                {
                    Id = searchedBook.Author.Id,
                    Name = searchedBook.Author.Name,
                    BirthDate = Timestamp.FromDateTime(searchedBook.Author.BirthDate.ToUniversalTime())
                },
                Price = (double)searchedBook.Price
            };

            return Task.FromResult(bookMessage);
        }
    }
}
