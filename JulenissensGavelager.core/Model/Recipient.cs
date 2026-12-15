namespace JulenissensGavelager.core.Model
{
    public class Recipient
    {
        public Guid Id {get; set;} // valgt og bruke Guid som Id for å sikre unik identifikasjon av mottakere
        public string NameOfRecipient {get; set;}
        public int AgeOfRecipient {get; set;}
        public string CityOfRecipient {get; set;}
        public Recipient(string nameOfRecipient, int ageOfRecipient, string cityOfRecipient)
        {
            Id = Guid.NewGuid();
            NameOfRecipient = nameOfRecipient;
            AgeOfRecipient = ageOfRecipient;
            CityOfRecipient = cityOfRecipient;
        }
    }
}