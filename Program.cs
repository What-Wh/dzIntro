using dzIntro.Entities;

namespace dzIntro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var dbContext = new AddDbContext();
            var gameRepository = new GameRepository(dbContext);

            var gamesToAdd = new GameModel[]
            {
                new GameModel { Name = "The Witcher 3: Wild Hunt", Studio = "CD Projekt RED", Style = "RPG" },
                new GameModel { Name = "God of War", Studio = "Santa Monica Studio", Style = "Action" },
                new GameModel { Name = "Minecraft", Studio = "Mojang", Style = "Sandbox" },
                new GameModel { Name = "Overwatch", Studio = "Blizzard Entertainment", Style = "Shooter" },
                new GameModel { Name = "The Legend of Zelda: Breath of the Wild", Studio = "Nintendo", Style = "Adventure" },
                new GameModel { Name = "Red Dead Redemption 2", Studio = "Rockstar Games", Style = "Action-Adventure" },
                new GameModel { Name = "Stardew Valley", Studio = "ConcernedApe", Style = "Simulation" },
                new GameModel { Name = "League of Legends", Studio = "Riot Games", Style = "MOBA" },
                new GameModel { Name = "Hollow Knight", Studio = "Team Cherry", Style = "Metroidvania" },
                new GameModel { Name = "Celeste", Studio = "Matt Makes Games", Style = "Platformer" }
            };

            //gameRepository.AddRangeGames(gamesToAdd);

            //var games = gameRepository.GetAllGames();

            //foreach (var game in games)
            //{
            //    Console.WriteLine(game);
            //}
        }
    }
}
