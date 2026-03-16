namespace SoGiaoCa.Application.DTOs
{
    public class BaseFormModel
    {
        public int Id { get; set; }
        public Guid SessionId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public Int16 Status { get; set; } 
        public bool? IsActive { get; set; } 
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
        public string? Description { get; set; }
        public int? UserId { get; set; }

    }
}
