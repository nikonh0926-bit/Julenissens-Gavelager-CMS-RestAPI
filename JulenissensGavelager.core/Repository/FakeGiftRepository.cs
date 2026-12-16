using JulenissensGavelager.core.Model;

namespace JulenissensGavelager.core.Repository;

public class FakeGiftRepository : IGiftRepository
{
    private readonly List<Gift> _gifts;

    public FakeGiftRepository()
    {
        _gifts = new List<Gift>
        {
            
        };
    }

    public async Task<List<Gift>> GetAllGiftsAsync()
    {
        return _gifts.ToList();
    }
    public async Task<Gift?> GetGiftByIdAsync(Guid id)
    {
        return _gifts.FirstOrDefault(g => g.Id == id);
    }
    public async Task<Gift> CreateGiftAsync(Gift gift)
    {
        _gifts.Add(gift);
        return gift;
    }
    public async Task<Gift> UpdateGiftAsync(Guid oldGuid, Gift gift)
    {
        var existingGift = _gifts.FirstOrDefault(g => g.Id == oldGuid);
        if (existingGift != null)
        {
            _gifts.Remove(existingGift);
            _gifts.Add(gift);
        }
        return gift;
    }
    public async Task<bool> DeleteGiftAsync(Guid id)
    {
        var gift = _gifts.FirstOrDefault(g => g.Id == id);
        if (gift != null)
        {
            _gifts.Remove(gift);
            return true;
        }
        return false;
    }
}