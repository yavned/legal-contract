namespace LegalContract.Server.Models
{
    internal record LegalContractEntity
    {
        public Guid Id { get; set; }
        public string AuthorName { get; set; } = default!;
        public string LegalEntityName { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
