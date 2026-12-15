using JulenissensGavelager.core.Model;
using JulenissensGaveLager.core.Repository;

namespace JulenissensGaveLager.core.Service;

public class RecipientService(IRecipientRepository repository)
{
    public List<Recipient> GetAllRecipientsAsync()
    {
        return repository.GetAllRecipientsAsync();
    }
}