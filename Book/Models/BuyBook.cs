namespace Book.Models
{
    public class BuyBook
    {
        public int Id { get; set; }
        public int userID { get; set; }
        public int bookID { get; set; }

        public double? total { get; set; }

        public DateTime buyBookDate { get; set; }
        public Book Book { get; set; }

        public User User { get; set; }


    }
}
                            