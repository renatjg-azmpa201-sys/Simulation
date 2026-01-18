namespace bilet4.Models
{
    public class Team : BaseEntity
    {
        public string FullName { get; set; }
        public string Image { get; set; }
        public int ProfessionId { get; set; }
        public Profession Profession { get; set; }
    }
}
