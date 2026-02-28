namespace Book.Models
{
    public class Role
    {
        public int? roleID { get; set; }
        public string? roleName { get; set; }
        public List<User>? Users { get; set; }
    }
}
