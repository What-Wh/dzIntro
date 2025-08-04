using dzIntro.Entities;

namespace dzIntro
{
    class GameRepository
    {
        private readonly AddDbContext _context;

        public GameRepository(AddDbContext context)
        {
            _context = context; 
        }

        public void AddGame(GameModel game)
        {
            _context.Games.Add(game);
            _context.SaveChanges();
        }

        public void AddRangeGames(params GameModel[] games)
        {
            _context.Games.AddRange(games);
            _context.SaveChanges();
        }

        public IQueryable<GameModel> GetAllGames()
        {
            return _context.Games;
        }
    }
}
