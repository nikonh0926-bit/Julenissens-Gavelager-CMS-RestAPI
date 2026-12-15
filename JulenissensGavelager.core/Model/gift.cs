namespace JulenissensGavelager.core.Model
{
    public class Gift
    {
        public Guid Id { get; set; } // valgt og bruke Guid som Id for å sikre unik identifikasjon av gaver
        public string Name { get; set; }
        public double Price { get; set; }
        public (Guid, ForeignKey) RecipientId { get; set; } // foreign key til Category
        public DateTime CreatedAt { get; set; }
        public Gift(string name, double price, Guid recipientId)
        {
            Id = Guid.NewGuid();
            Name = name;
            Price = price;
            RecipientId = recipientId;
            CreatedAt = DateTime.UtcNow;
        }
    }

}