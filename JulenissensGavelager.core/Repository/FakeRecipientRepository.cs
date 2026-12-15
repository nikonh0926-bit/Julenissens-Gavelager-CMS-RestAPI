using JulenissensGavelager.core.Model;

namespace JulenissensGaveLager.core.Repository;

public class FakeRecipientRepository : IRecipientRepository
{
    private readonly List<Recipient> _recipients;

    public FakeRecipientRepository()
    {
        _recipients = new List<Recipient>
        {
            
        };
    }

    public List<Recipient> GetAllRecipientsAsync()
    {
        return _recipients;
    }
}