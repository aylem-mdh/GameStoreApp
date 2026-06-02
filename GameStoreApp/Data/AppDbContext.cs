using Microsoft.EntityFrameworkCore;
using GameStoreApp.Models;

namespace GameStoreApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<VideoGame> VideoGames { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=games.db");
        }
    }
   
    }
