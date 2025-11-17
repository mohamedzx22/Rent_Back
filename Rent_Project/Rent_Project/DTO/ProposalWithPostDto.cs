namespace Rent_Project.DTO
{
    public class ProposalWithPostDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public int PostId { get; set; }
        public string PostTitle { get; set; }
        public int Status { get; set; }
        public string DocumentBase64 { get; set; }
        public int rental_status { get; set; }
        public string Image { get; set; }
    }
}

