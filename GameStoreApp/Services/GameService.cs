using GameStoreApp.Data;
using GameStoreApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStoreApp.Services
{
    public class GameService
    {
        // CREATE
        public async Task AddGameAsync()
        {
            Console.Write("Título: ");
            string? title = Console.ReadLine();

            Console.Write("Género: ");
            string? genre = Console.ReadLine();

            Console.Write("Precio: ");
            string? priceInput = Console.ReadLine();

            Console.Write("Stock: ");
            string? stockInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(genre))
            {
                Console.WriteLine("Campos obligatorios.");
                return;
            }

            if (!double.TryParse(priceInput, out double price))
            {
                Console.WriteLine("Precio inválido.");
                return;
            }

            if (!int.TryParse(stockInput, out int stock))
            {
                Console.WriteLine("Stock inválido.");
                return;
            }

            var game = new VideoGame
            {
                Title = title,
                Genre = genre,
                Price = price,
                Stock = stock
            };

            using var context = new AppDbContext();

            await context.VideoGames.AddAsync(game);
            await context.SaveChangesAsync();

            Console.WriteLine("Juego añadido correctamente.");
        }

        // READ
        public async Task ShowGamesAsync()
        {
            using var context = new AppDbContext();

            var games = await context.VideoGames.ToListAsync();

            games = games
                .OrderBy(g => g.Price)
                .ToList();

            if (games.Count == 0)
            {
                Console.WriteLine("No hay juegos.");
                return;
            }

            foreach (var game in games)
            {
                Console.WriteLine($"ID: {game.Id}");
                Console.WriteLine($"Título: {game.Title}");
                Console.WriteLine($"Género: {game.Genre}");
                Console.WriteLine($"Precio: {game.Price:F2}€");
                Console.WriteLine($"Stock: {game.Stock}");
                Console.WriteLine("------------------------");
            }
        }

        // UPDATE
        public async Task UpdateGameAsync()
        {
            using var context = new AppDbContext();

            Console.Write("ID del juego: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            var game = await context.VideoGames.FindAsync(id);

            if (game == null)
            {
                Console.WriteLine("Juego no encontrado.");
                return;
            }

            Console.Write("Nuevo título: ");
            game.Title = Console.ReadLine();

            Console.Write("Nuevo género: ");
            game.Genre = Console.ReadLine();

            Console.Write("Nuevo precio: ");

            if (double.TryParse(Console.ReadLine(), out double price))
            {
                game.Price = price;
            }

            Console.Write("Nuevo stock: ");

            if (int.TryParse(Console.ReadLine(), out int stock))
            {
                game.Stock = stock;
            }

            await context.SaveChangesAsync();

            Console.WriteLine("Juego actualizado correctamente.");
        }

        // DELETE
        public async Task DeleteGameAsync()
        {
            using var context = new AppDbContext();

            Console.Write("ID del juego: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            var game = await context.VideoGames.FindAsync(id);

            if (game == null)
            {
                Console.WriteLine("Juego no encontrado.");
                return;
            }

            context.VideoGames.Remove(game);

            await context.SaveChangesAsync();

            Console.WriteLine("Juego eliminado correctamente.");
        }

        // SEARCH BY GENRE
        public async Task SearchByGenreAsync()
        {
            using var context = new AppDbContext();

            Console.Write("Género: ");
            string? genre = Console.ReadLine();

            var games = await context.VideoGames
                .Where(g => g.Genre != null &&
                            g.Genre.ToLower() == genre!.ToLower())
                .ToListAsync();

            if (games.Count == 0)
            {
                Console.WriteLine("No se encontraron juegos.");
                return;
            }

            foreach (var game in games)
            {
                Console.WriteLine($"ID: {game.Id}");
                Console.WriteLine($"Título: {game.Title}");
                Console.WriteLine($"Precio: {game.Price:F2}€");
                Console.WriteLine($"Stock: {game.Stock}");
                Console.WriteLine("------------------------");
            }
        }
    }
}



