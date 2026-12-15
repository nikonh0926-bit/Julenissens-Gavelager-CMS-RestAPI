using JulenissensGavelager.core.Model;

namespace JulenissensGaveLager.core.Repository;
public interface IRecipientRepository
{
    public List<Recipient> GetAllRecipientsAsync();
}