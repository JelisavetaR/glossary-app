namespace GlossaryAPI.Models
{
    public class GlossaryTerm
    {
        public int Id { get; set; }
        public string Term { get; set; }
        public string Definition { get; set; }
        public TermStatus Status { get; set; } = TermStatus.Draft;
        public string Author { get; set; }
    }
}
