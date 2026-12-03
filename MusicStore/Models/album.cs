namespace MusicStore.Models
{
    public class Album
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public string Title { get; set; } = "";
        public string ArtistName { get; set; } = "";
        public decimal Price { get; set; }
        public string Genre { get; set; } = "";
    }
}