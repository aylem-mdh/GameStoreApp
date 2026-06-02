namespace GameStoreApp.Models
{
    public class VideoGame
    {
        public int Id { get; set; }

        public string? Title { get; set; }

        public string? Genre { get; set; }

        public double Price { get; set; }

        public int Stock { get; set; }
    }
}