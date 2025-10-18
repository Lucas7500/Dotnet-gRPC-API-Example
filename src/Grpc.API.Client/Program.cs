using Google.Protobuf.WellKnownTypes;
using Grpc.API.Server;
using Grpc.Core;
using Grpc.Net.Client;

var channel = GrpcChannel.ForAddress("https://localhost:7034");

var client = new CatalogService.CatalogServiceClient(channel);

Console.WriteLine("Listing all books in the catalog:");

Console.WriteLine("------------------------------------------------");

using var call = client.ListBooks(new Empty());

await foreach (var book in call.ResponseStream.ReadAllAsync())
{
    Console.WriteLine(
        $"ID: {book.Id}, " +
        $"Title: {book.Title}, " +
        $"Author: {book.Author.Name}, " +
        $"Price: ${book.Price}");
}

Console.WriteLine("------------------------------------------------");

Console.WriteLine("Fetching book with ID 2:");

var bookResponse = await client.GetBookAsync(new GetBookRequest { Id = 2 });

Console.WriteLine(
        $"ID: {bookResponse.Id}, " +
        $"Title: {bookResponse.Title}, " +
        $"Author: {bookResponse.Author.Name}, " +
        $"Price: ${bookResponse.Price}");