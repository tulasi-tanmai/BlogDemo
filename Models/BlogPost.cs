namespace BlogDemo.Models
{
    public class BlogPost
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string Slug { get; set; }//url-friendly version of the title/URL
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; }

    }
}
