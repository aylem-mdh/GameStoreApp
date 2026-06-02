
using GameStoreApp.Services;

GameService service = new GameService();

bool exit = false;

while (!exit)
{
    Console.WriteLine("\n===== GAME STORE =====");

    Console.WriteLine("1. Añadir juego");
    Console.WriteLine("2. Mostrar juegos");
    Console.WriteLine("3. Actualizar juego");
    Console.WriteLine("4. Eliminar juego");
    Console.WriteLine("5. Buscar por género");
    Console.WriteLine("6. Salir");

    Console.Write("Selecciona una opción: ");

    string option = Console.ReadLine();

    switch (option)
    {
        case "1":
            await service.AddGameAsync();
            break;

        case "2":
            await service.ShowGamesAsync();
            break;

        case "3":
            await service.UpdateGameAsync();
            break;

        case "4":
            await service.DeleteGameAsync();
            break;

        case "5":
            await service.SearchByGenreAsync();
            break;

        case "6":
            exit = true;
            break;

        default:
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("Opción inválida.");

            Console.ResetColor();
            break;
    }
}





