namespace Book.Models
{
    public class Comment
    {
        public int commentId { get; set; }
        public int bookID { get; set; }  
        public string userId { get; set; }  
        public string Content { get; set; }  
        public DateTime commentDate { get; set; }  

         
    }

}
