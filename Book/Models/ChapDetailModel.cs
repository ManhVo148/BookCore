namespace Book.Models
{
    public class ChapDetailModel
    {
        public Chapters chapters { get; set; }

        public Book books { get; set; }
        public List<Comment> Comments { get; set; }

        public string Content { get; set; }
    }
}
